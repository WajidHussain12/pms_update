using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMS.Domain.Common
{
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }


    //public abstract class AuditableEntity : BaseEntity
    //{
    //    public int CreatedBy { get; set; }
    //    public DateTime CreatedOn { get; set; } = DateTime.Now;
    //    public int? UpdatedBy { get; set; }
    //    public DateTime? UpdatedOn { get; set; }
    //}
}