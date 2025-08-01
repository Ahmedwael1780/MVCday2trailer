using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace MVCday2trailer.Models
{
    public class Student
    {
        

            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
            public string Address { get; set; }


            [ForeignKey(nameof(Department))]
            public int DeptId { get; set; }
            public virtual Department Department { get; set; }
        }

    }

