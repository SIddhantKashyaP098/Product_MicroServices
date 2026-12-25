using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DataAccessLayer.Entities
{
    public class Product
    {
        [Key]
        public Guid ProductId {  get; set; }
        public String ProductName {  get; set; }
        public String Category {  get; set; }
        public double? UnitPrice {  get; set; }
        public int? QuantityInStock {  get; set; }


    }
}
