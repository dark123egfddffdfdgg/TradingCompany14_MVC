using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace TradingCompany.MVC.Models;
public class LoginVm {
    [Required(ErrorMessage="Введіть логін"), StringLength(100)] public string Login {get;set;} = "";
    [Required(ErrorMessage="Введіть пароль"), StringLength(256), DataType(DataType.Password)] public string Password {get;set;} = "";
}
// DTO відокремлює дані, які передаються у вебшар, від моделей сховища.
public record ProductDto(int Id, string Name, string Sku, decimal UnitPrice, int StockQuantity);
public class ProductVm { public int Id {get;set;} public string Name {get;set;}=""; public string Sku {get;set;}=""; public decimal UnitPrice {get;set;} public int StockQuantity {get;set;} }
public class ProductsVm { public string Text {get;set;}=""; public string SortBy {get;set;}="id"; public bool Descending {get;set;} public List<ProductVm> Items {get;set;}=[]; }
public class OrderSummaryVm { public int Id {get;set;} public string Supplier {get;set;}=""; public DateOnly Date {get;set;} public string Status {get;set;}=""; public decimal Total {get;set;} }
public class LineVm {
    [Range(1,int.MaxValue,ErrorMessage="Оберіть товар")] public int ProductId {get;set;}
    [Range(1,int.MaxValue,ErrorMessage="Кількість має бути додатною")] public int Quantity {get;set;}=1;
    [Range(typeof(decimal), "0", "9999999999.99",
     ParseLimitsInInvariantCulture = true,
     ErrorMessage = "Некоректна ціна")]
    public decimal UnitPrice { get; set; }
}
public class OrderEditVm : IValidatableObject {
    [Range(0,int.MaxValue)] public int Id {get;set;}
    [Range(1,int.MaxValue,ErrorMessage="Оберіть постачальника")] public int SupplierId {get;set;}
    [DataType(DataType.Date)] public DateOnly Date {get;set;}=DateOnly.FromDateTime(DateTime.Today);
    [Required, RegularExpression("Draft|Ordered|Cancelled",ErrorMessage="Некоректний статус")] public string Status {get;set;}="Draft";
    public List<LineVm> Lines {get;set;}=[];
    public IEnumerable<ValidationResult> Validate(ValidationContext context) {
        if (Lines.Count == 0 || Lines.Count > 100) yield return new ValidationResult("Додайте від 1 до 100 товарів", new[] { nameof(Lines) });
    }
    [ValidateNever] public List<TradingCompany.DAL.Models.Supplier> Suppliers {get;set;}=[];
    [ValidateNever] public List<ProductVm> Products {get;set;}=[];
}
