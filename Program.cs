using Azure;
using System.Net;
using EFCoreAssignment_01.Context;
using EFCoreAssignment_01.Models;
using Microsoft.Data.SqlClient;
namespace EFCoreAssignment_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region CRUD
            #region Students
            //Students student = new Students("Ahmed", "Sayed", "Cairo", 24, 10);
            //using DITIDbContext context = new DITIDbContext();
            //context.Student.Add(student);
            //context.SaveChanges();

            //context.Student.ToList().print();

            //var S_update = context.Student.Where(x => x.Id == 2);
            //if (S_update != null)
            //{
            //    S_update.First().Address = "Alex";
            //    context.SaveChanges();
            //}
            //context.Student.ToList().print();

            //var S_delete = context.Student.FirstOrDefault(x => x.Id == 1);
            //if (S_delete != null)
            //{
            //    context.Student.Remove(S_delete);
            //    context.SaveChanges();
            //}
            #endregion
            //______________________________
            #region Courses
            //Courses Course = new Courses( 1, 12 , "Database", " hello world", 1);
            //using DITIDbContext context = new DITIDbContext();
            //context.Course.Add(Course);
            //context.SaveChanges();

            //context.Course.ToList().print();

            //var C_update = context.Course.Where(x => x.Id == 1);
            //if (C_update != null)
            //{
            //    C_update.First().Duration = 13;
            //    context.SaveChanges();
            //}
            //context.Course.ToList().print();

            //var C_delete = context.Course.FirstOrDefault(x => x.Id == 1);
            //if (C_delete != null)
            //{
            //    context.Course.Remove(C_delete);
            //    context.SaveChanges();
            //}
            //context.Course.ToList().print();
            #endregion
            //______________________________
            #region Courses_Instructors
            //Course_Ins Course_Ins = new Course_Ins(1 , 1 , "good");
            //using DITIDbContext context = new DITIDbContext();
            //context.Course_Ins.Add(Course_Ins);
            //context.SaveChanges();

            //context.Course_Ins.ToList().print();

            //var C_update = context.Course_Ins.Where(x => x.Inst_ID == 1);
            //if (C_update != null)
            //{
            //    C_update.First().Evaluate = "VeryGood";
            //    context.SaveChanges();
            //}
            //context.Course_Ins.ToList().print();

            //var C_delete = context.Course_Ins.FirstOrDefault(x => x.Inst_ID == 1);
            //if (C_delete != null)
            //{
            //    context.Course_Ins.Remove(C_delete);
            //    context.SaveChanges();
            //}
            //context.Course_Ins.ToList().print();
            #endregion
            //______________________________
            #region Departments
            //Departments Departments = new Departments("AS1" , 10);
            //using DITIDbContext context = new DITIDbContext();
            //context.Department.Add(Departments);
            //context.SaveChanges();

            //context.Course_Ins.ToList().print();

            //var C_update = context.Department.Where(x => x.Id == 1);
            //if (C_update != null)
            //{
            //    C_update.First().Name = "AS2";
            //    context.SaveChanges();
            //}
            //context.Department.ToList().print();

            //var C_delete = context.Department.FirstOrDefault(x => x.Id == 1);
            //if (C_delete != null)
            //{
            //    context.Department.Remove(C_delete);
            //    context.SaveChanges();
            //}
            //context.Department.ToList().print();
            #endregion
            //______________________________
            #region Instructors
            //Instructors Instructor = new Instructors("Mohamed",90.00M,190.1M,11.00M,10);
            //using DITIDbContext context = new DITIDbContext();
            //context.Instructors.Add(Instructor);
            //context.SaveChanges();

            //context.Instructors.ToList().print();

            //var C_update = context.Instructors.Where(x => x.Id == 1);
            //if (C_update != null)
            //{
            //    C_update.First().Name = "Gamal";
            //    context.SaveChanges();
            //}
            //context.Instructors.ToList().print();

            //var C_delete = context.Instructors.FirstOrDefault(x => x.Id == 1);
            //if (C_delete != null)
            //{
            //    context.Instructors.Remove(C_delete);
            //    context.SaveChanges();
            //}
            //context.Instructors.ToList().print();
            #endregion
            //______________________________
            #region Students_Courses
            //Stud_Courses Stud_Course = new Stud_Courses(890);
            //using DITIDbContext context = new DITIDbContext();
            //context.Stud_Course.Add(Stud_Course);
            //context.SaveChanges();

            //context.Stud_Course.ToList().print();

            //var C_update = context.Stud_Course.Where(x => x.Course_Id == 1);
            //if (C_update != null)
            //{
            //    C_update.First().Grade = 900;
            //    context.SaveChanges();
            //}
            //context.Stud_Course.ToList().print();

            //var C_delete = context.Stud_Course.FirstOrDefault(x => x.Id == 1);
            //if (C_delete != null)
            //{
            //    context.Stud_Course.Remove(C_delete);
            //    context.SaveChanges();
            //}
            //context.Stud_Course.ToList().print();
            #endregion
            //______________________________
            #region Topic
            Topics Topic = new Topics("Programming");
            using DITIDbContext context = new DITIDbContext();
            context.Topic.Add(Topic);
            context.SaveChanges();

            context.Topic.ToList().print();

            var C_update = context.Topic.Where(x => x.Id == 1);
            if (C_update != null)
            {
                C_update.First().Name = "database";
                context.SaveChanges();
            }
            context.Topic.ToList().print();

            var C_delete = context.Topic.FirstOrDefault(x => x.Id == 1);
            if (C_delete != null)
            {
                context.Topic.Remove(C_delete);
                context.SaveChanges();
            }
            context.Topic.ToList().print();
            #endregion
            #endregion


            Console.ReadKey();
        }
    }
}
