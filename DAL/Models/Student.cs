namespace DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Student")]
    public partial class Student
    {
        [StringLength(20)]
        public string studentID { get; set; }

        [StringLength(200)]
        public string fullname { get; set; }

        public double? AverageScore { get; set; }

        public int? facultyID { get; set; }

        public int? majorID { get; set; }

        [StringLength(255)]
        public string avatar { get; set; }

        public virtual Faculty Faculty { get; set; }

        public virtual Major Major { get; set; }
    }
}
