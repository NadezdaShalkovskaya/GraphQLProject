using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GraphQLProject.DataAccess.Entiti
{
    public class Department
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DepatmentID { get; set; }
        [Required]
        public string? Name { get; set; }
        public ICollection<Employee> Employees { get; set; }

    
    }
}
