using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace BookHaven.DAL.Models { public class Sale { [Key] public int SaleID { get; set; } public DateTime SaleDate { get; set; } public decimal SubTotal { get; set; } public decimal FinalTotal { get; set; } public int? CustomerID { get; set; } public int? DiscountID { get; set; } public virtual Customer Customer { get; set; } public virtual Discount Discount { get; set; } public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>(); } }