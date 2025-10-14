using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Models
{
    public class Student
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public decimal Grade { get; set; }


        //public Course Course { get; set; }


    }
}
