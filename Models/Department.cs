
using Microsoft.EntityFrameworkCore;
using MVCday2trailer.Models;
using System.ComponentModel.DataAnnotations;

public class Department
{



    [Key]
    public int DeptId { get; set; }
    public string DeptName { get; set; }
    public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();

}




