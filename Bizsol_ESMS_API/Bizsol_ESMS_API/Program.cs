using Bizsol_ESMS_API.Interface;
using Bizsol_ESMS_API.Service;
using Bizsol_ESMS_API.Services;
using Microsoft.Graph;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//JSON Serializer
builder.Services.AddControllers().AddNewtonsoftJson(options =>
options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore).AddNewtonsoftJson(options =>
options.SerializerSettings.ContractResolver = new DefaultContractResolver());

JsonConvert.DefaultSettings = () => new JsonSerializerSettings
{
    DateTimeZoneHandling = DateTimeZoneHandling.Local
};

builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers();
builder.Services.AddTransient<IUOM, UOMService>();
builder.Services.AddTransient<IHSNMaster, HSNMasterService>();
builder.Services.AddTransient<IDropDown, DropDownService>();
builder.Services.AddTransient<ILocationMaster, LocationMasterService>();
builder.Services.AddTransient<IGroupMaster, GroupMasterService>();
builder.Services.AddTransient<ISubGroupMaster, SubGroupMasterService>();
builder.Services.AddTransient<ICategory, CategoryService>();
builder.Services.AddTransient<IBrandMaster, BrandMasterService>();
builder.Services.AddTransient<IWarehouse, WarehouseService>();
builder.Services.AddTransient<IItemMaster, ItemMasterService>();
builder.Services.AddTransient<IUserMaster, UserMasterService>();
builder.Services.AddTransient<IDesignationMaster, DesignationMasterService>();
builder.Services.AddTransient<IUserGroupMaster, UserGroupMasterService>();
builder.Services.AddTransient<IConfigItemMaster, ConfigItemMasterService>();
builder.Services.AddTransient<ICity, CityMasterService>();
builder.Services.AddTransient<IStateMaster,StateMasterServices>();
builder.Services.AddTransient<ICustomerType,CustomerTypeService>();
builder.Services.AddTransient<IClientTypeMaster, ClientTypeMasterService>();
builder.Services.AddTransient<IBankMaster, BankMasterService>();
builder.Services.AddTransient<ICurrentDate,CurrentDateService>();
builder.Services.AddTransient<IOrder,OrderService>();
builder.Services.AddTransient<IOrderCancellation, OrderCancellationService>();
builder.Services.AddTransient<IMRNMaster,MRNMasterService>();
builder.Services.AddTransient<IDispatchOrder,DispatchOrderService>();
builder.Services.AddTransient<IItemOpeningBalance, ItemOpeningBalanceService>();
builder.Services.AddTransient<IPrefixConfiguration, PrefixConfigurationService>();
builder.Services.AddTransient<IGatePass, GatePassService>();
builder.Services.AddTransient<ICheckRelatedRecord, CheckRelatedRecordService>();
builder.Services.AddTransient<IEmployeeMaster,EmployeeMasterServices>();
builder.Services.AddTransient<IReport,ReportService>();
builder.Services.AddTransient<IReasonMaster, ReasonMasterService>();
builder.Services.AddTransient<ITATConfiguration, TATConfigurationService>();
builder.Services.AddTransient<IMailConfiguration, MailConfigurationService>();
builder.Services.AddTransient<IHolidayMaster, HolidayMasterService>();
builder.Services.AddTransient<IStockAuditConfig, StockAuditConfigService>();
builder.Services.AddTransient<IHelpDesk, HelpdeskService>();
builder.Services.AddTransient<ILogin, LoginService>();
builder.Services.AddTransient<IPaymentEntry, PaymentEntryService>();
builder.Services.AddTransient<ICompanyMaster, CompanyMasterService>();
builder.Services.AddTransient<IScanToBill, ScanToBillService>();
builder.Services.AddTransient<ITicketMaster, TicketMasterService>();
builder.Services.AddTransient<IFixParameter, FixParameterService>();
builder.Services.AddTransient<IVendorReplacementOut, VendorReplacementOutService>();
builder.Services.AddTransient<IVendorReplacementIn, VendorReplacementInService>();
builder.Services.AddTransient<IRetailerReplacementIn, RetailerReplacementInService>();
builder.Services.AddTransient<IRetailerReplacementOut, RetailerReplacementOutService>();
builder.Services.AddTransient<IPriceListMaster, PriceListMasterService>();
builder.Services.AddTransient<IPdfExtractionService, PdfExtractionService>();
builder.Services.AddTransient<IStockAuditmaster, StockAuditmasterService>();
builder.Services.AddTransient<IWarehouseStockTransferService, WarehouseStockTransferService>();
builder.Services.AddTransient<IAccountAppIntegration, AccountAppIntegrationService>();
builder.Services.AddTransient<IDocumentMaster, DocumentMasterService>();

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 52_428_800; // 50 MB for PDF upload
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseCors(c => c.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod());
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
