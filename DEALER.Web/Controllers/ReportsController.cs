using AspNetCore.Reporting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Reflection;

namespace DEALER.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        private readonly IReportServices _services;

        public ReportsController(IReportServices services, IWebHostEnvironment webHostEnvironment)
        {
            _services = services;

            this._webHostEnvironment = webHostEnvironment;
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }

        [HttpGet("OrderDetail/{orderId}")]
        public IActionResult OrderDetail(int orderId)
        {
            var dt = _services.PrintInvoiceById(orderId);
            return Ok(dt);
        }

        [HttpGet("OrderDetailsReport/{orderId}")]
        public IActionResult OrderReport(int orderId)
        {
            var dt = _services.PrintInvoiceById(orderId);
            var allOrderlist = _services.GetOrderDataById(orderId);
            var company = _services.GetCompanyInfo();

            return RenderRdlcReport(
                "OrderDetails.rdlc",
                "ReportParameterOrderDetails",
                "Order Details",
                ("DataSetOrderDetails", dt),
                ("DataSetGetOrderDataById", allOrderlist),
                ("DataSetCompanyInfo", company));
        }

        [HttpGet("OrderDetailsA4Report/{orderId}")]
        public IActionResult OrderA4Report(int orderId)
        {
            var dt = _services.OrderInfoById(orderId);
            var allOrderlist = _services.GetOrderDataById(orderId);
            var company = _services.GetCompanyInfo();

            return RenderRdlcReport(
                "OrderDetailsA4.rdlc",
                "ReportParameterOrderA4Details",
                "Order Details",
                ("DataSetOrderInfoById", dt),
                ("DataSetGetOrderDataById", allOrderlist),
                ("DataSetCompanyInfoForA4", company));
        }

        [HttpGet("DuePaymentReport/{customerId:int}/{paymentId:int}")]
        public IActionResult DuePaymentReport(int customerId, int paymentId)
        {
            var dt = _services.DuePayment(paymentId);
            var company = _services.GetCompanyInfo();
            var customerInfo = _services.GetCustomerInfo(customerId);

            return RenderRdlcReport(
                "DuePaymentReport.rdlc",
                "ReportParameterDuePayment",
                "Customer Due Payment",
                ("DataSetDuePayment", dt),
                ("DataSetCompanyInfo", company),
                ("DataSetCustomerInfo", customerInfo));
        }

        /// <summary>
        /// Renders an RDLC report to PDF. The report definition files live in
        /// wwwroot/Reports; if one is missing a 404 with a clear message is returned
        /// instead of a server error.
        /// </summary>
        private IActionResult RenderRdlcReport(string fileName, string parameterName, string parameterValue,
            params (string Name, DataTable Data)[] dataSources)
        {
            var path = Path.Combine(_webHostEnvironment.WebRootPath, "Reports", fileName);
            if (!System.IO.File.Exists(path))
            {
                return NotFound($"রিপোর্ট ফাইল পাওয়া যায়নি: {fileName}");
            }

            var parameters = new Dictionary<string, string>
            {
                { parameterName, parameterValue }
            };

            LocalReport localReport = new LocalReport(path);

            // Enable external images using reflection
            BindingFlags bindFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
            FieldInfo field = localReport.GetType().GetField("localReport", bindFlags);
            object rptObj = field.GetValue(localReport);
            Type type = rptObj.GetType();
            PropertyInfo pi = type.GetProperty("EnableExternalImages", bindFlags);
            pi.SetValue(rptObj, true, null);

            foreach (var source in dataSources)
            {
                localReport.AddDataSource(source.Name, source.Data);
            }

            var result = localReport.Execute(RenderType.Pdf, 1, parameters, "");
            return File(result.MainStream, "application/pdf");
        }
    }
}
