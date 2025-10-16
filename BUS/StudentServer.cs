using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity.Migrations;
namespace BUS
{
    public class StudentServer
    {
        public List<Student> GetAll()
        {
            Model1 context = new Model1(); 
            return context.Students.ToList();
        }
        public List<Student> GetAllWhoHasNoMajor()
        {
            Model1 context = new Model1();
            return context.Students.Where(p => p.majorID == null).ToList();
        }

        public List<Student> GetAllWhoHasNoMajor(int facultyID)
        {
            Model1 context = new Model1();
            return context.Students
                .Where(p => p.majorID == null && p.facultyID == facultyID)
                .ToList();
        }

        public Student FindById(string studentId)
        {
            Model1 context = new Model1();
            return context.Students.FirstOrDefault(p => p.studentID == studentId);
        }

        public void InsertUpdate(Student s)
        {
            Model1 context = new Model1 ();
            context.Students.AddOrUpdate(s);
            context.SaveChanges();
        }
        public void Delete(string studentID)
        {
            using (Model1 context = new Model1())
            {
                var student = context.Students.FirstOrDefault(s => s.studentID == studentID);
                if (student != null)
                {
                    context.Students.Remove(student);
                    context.SaveChanges();
                }
            }

        }


    }
}
