namespace DEALER.DataAccess
{
        public class ExtraReturnProductManager : BaseDataManager, IExtraReturnProduct
        {
            public ExtraReturnProductManager(DEALERContext model) : base(model)
            {
            }

        public bool CreateExtraReturnProduct(ExtraReturnProduct ExtraReturnProduct)
        {
            if (ExtraReturnProduct == null || ExtraReturnProduct.ExtraReturnProductDetails == null || !ExtraReturnProduct.ExtraReturnProductDetails.Any())
            {
                return false;
            }

            try
            {
                var details = ExtraReturnProduct.ExtraReturnProductDetails;
                ExtraReturnProduct.ExtraReturnProductDetails = null;

                _dbContext.ExtraReturnProducts.Add(ExtraReturnProduct);

                _dbContext.SaveChanges(); // Save to generate Customer Product Return ID

                var returnId = ExtraReturnProduct.Id;
                foreach (var item in details)
                {
                    if (item != null)
                    {
                        ExtraReturnProductDetails ExtraReturnProductDetails = new();

                        ExtraReturnProductDetails = item;
                        ExtraReturnProductDetails.Id = 0;
                        ExtraReturnProductDetails.ExtraReturnProductId = returnId;
                        _dbContext.ExtraReturnProductDetails.Add(item);

                        Product product = _dbContext.Products.FirstOrDefault(p => p.Id == item.ProductId);
                        product.StockQty += item.Quantity;

                        _dbContext.SaveChanges();
                    }
                }

                var lastPayment = _dbContext.CustomerPaymentHistories
                                 .Where(p => p.CustomerId == ExtraReturnProduct.CustomerId)
                                 .OrderByDescending(p => p.Id)
                                 .FirstOrDefault();

                double totalDueBefore = lastPayment?.TotalDueAfterPayment ?? 0; // If no previous payment, due is 0
                double totalDueAfter = totalDueBefore - ExtraReturnProduct.TotalAmount;

                // Add new entry to Customer Payment History
                var payment = new CustomerPaymentHistory()
                {
                    CustomerId = ExtraReturnProduct.CustomerId,
                    OrderId = ExtraReturnProduct.OrderId,
                    ExtraReturnProductId = ExtraReturnProduct.Id,
                    PaymentDate = ExtraReturnProduct.Date,
                    PaymentMethodId = 17,
                    TransactionID = string.Empty,
                    Number = string.Empty,
                    TotalAmountThisOrder = 0,
                    AmountPaid = ExtraReturnProduct.TotalAmount,
                    TotalDueBeforePayment = totalDueBefore,
                    TotalDueAfterPayment = totalDueAfter
                };

                _dbContext.CustomerPaymentHistories.Add(payment);
                _dbContext.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                return false;
                throw;
            }
        }

        public bool UpdateExtraReturnProduct(ExtraReturnProduct extraReturnProduct)
        {
            if (extraReturnProduct == null)
                return false;

            using var transaction = _dbContext.Database.BeginTransaction();

            try
            {
                // OLD data (not tracked)
                var oldReturn = _dbContext.ExtraReturnProducts
                    .Include(x => x.ExtraReturnProductDetails)
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Id == extraReturnProduct.Id);

                // EXISTING data (tracked)
                var existingReturn = _dbContext.ExtraReturnProducts
                    .Include(x => x.ExtraReturnProductDetails)
                    .FirstOrDefault(x => x.Id == extraReturnProduct.Id);

                if (existingReturn == null)
                    return false;

                /* -------------------------
                   Update header fields
                --------------------------*/
                existingReturn.Date = extraReturnProduct.Date;
                existingReturn.TotalAmount = extraReturnProduct.TotalAmount;
                existingReturn.ExtraReturnProductDetails = extraReturnProduct.ExtraReturnProductDetails;

                /* -------------------------
                   PRODUCT STOCK UPDATE
                   (same logic as UpdatePurchase)
                --------------------------*/
                var oldDetails = oldReturn?.ExtraReturnProductDetails ?? new List<ExtraReturnProductDetails>();
                var newDetails = existingReturn?.ExtraReturnProductDetails ?? new List<ExtraReturnProductDetails>();

                var allProductIds = oldDetails.Select(x => x.ProductId)
                    .Union(newDetails.Select(x => x.ProductId))
                    .Distinct();

                foreach (var productId in allProductIds)
                {
                    var oldQty = oldDetails.FirstOrDefault(x => x.ProductId == productId)?.Quantity ?? 0;
                    var newQty = newDetails.FirstOrDefault(x => x.ProductId == productId)?.Quantity ?? 0;

                    var qtyDifference = newQty - oldQty;

                    if (qtyDifference != 0)
                    {
                        var product = _dbContext.Products.FirstOrDefault(p => p.Id == productId);
                        if (product != null)
                        {
                            product.StockQty += qtyDifference;
                        }
                    }
                }

                _dbContext.SaveChanges();

                /* -------------------------
                   Update Customer Payment
                --------------------------*/
                var payment = _dbContext.CustomerPaymentHistories
                    .FirstOrDefault(p => p.ExtraReturnProductId == extraReturnProduct.Id);

                if (payment != null)
                {
                    var amountDifference = oldReturn.TotalAmount - extraReturnProduct.TotalAmount;

                    payment.PaymentDate = extraReturnProduct.Date;
                    payment.AmountPaid = extraReturnProduct.TotalAmount;
                    payment.TotalDueAfterPayment =
                        (payment.TotalDueAfterPayment + oldReturn.TotalAmount) - extraReturnProduct.TotalAmount;

                    _dbContext.SaveChanges();

                    RecalculateCustomerPaymentsAsync(payment.CustomerId, payment.Id, amountDifference);
                }

                transaction.Commit();
                return true;
            }
            catch (Exception)
            {
                transaction.Rollback();
                return false;
            }
        }

        private void RecalculateCustomerPaymentsAsync(int customerId, int id, double amount)
        {
            if (amount == 0)
                return;

            try
            {
                var payments = _dbContext.CustomerPaymentHistories
                                   .Where(p => p.CustomerId == customerId && p.Id > id)
                                   .OrderBy(p => p.Id)
                                   .ToList();

                if (!payments.Any() || payments.Count() == 0 || payments is null)
                {
                    return;
                }

                foreach (var payment in payments)
                {
                    payment.TotalDueBeforePayment += amount;
                    payment.TotalDueAfterPayment += amount;
                }

                _dbContext.SaveChanges();
            }
            catch
            {
                throw;
            }
        }

        public async Task<ExtraReturnProduct> GetExtraReturnProductByOrderId(int orderId)
        {
            try
            {
                return await _dbContext.ExtraReturnProducts
                    .Include(o => o.ExtraReturnProductDetails)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);
            }
            catch (Exception ex)
            {
                // Optionally log the exception
                return null;
                throw;
            }
        }

        public async Task<IEnumerable<ExtraReturnProductListDto>> GetListByOrderIdAsync(int orderId)
        {
            return await _dbContext.ExtraReturnProductDetails
                .Where(d => d.ExtraReturnProduct.OrderId == orderId
                            && !d.ExtraReturnProduct.IsDeleted)
                .Select(d => new ExtraReturnProductListDto
                {
                    Id = d.Id,
                    ProductName = d.Product.Name,
                    UnitPrice = d.UnitPrice,
                    Quantity = d.Quantity
                })
                .ToListAsync();
        }
    }
}