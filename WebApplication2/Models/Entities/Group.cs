using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models.Entities
{
    public class Group
    {
        [Key]
        public string GroupNumber { get; set; }

        public string DepartmentId { get; set; }
    }
}