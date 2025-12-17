using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Enginio.Employees.Domain.Models;

//CREATE TABLE employees (
//id INT PRIMARY KEY,
//managerid INT NULL,
//name VARCHAR(100) NOT NULL,
//CONSTRAINT fk_manager
//    FOREIGN KEY(managerid) REFERENCES employees(id)
//);


public class Employee
{
    public int Id { get; set; }

    //CREATE INDEX idx_employees_managerid ON employees(managerid);
    public int? ManagerId { get; set; }
    public string Name { get; set; } = null!;
    public List<Employee> Subordinates { get; set; } = [];
}

//EF Core Model
//public class Employee
//{
//    [Key]
//    public int Id { get; set; }
//    [MaxLength(100)]
//    [Required]
//    //iwould personally use type text in db
//    public required string Name { get; set; }

//    [ForeignKey(nameof(Manager))]
//    public long? ManagerId { get; set; }
//    public Employee? Manager { get; set; }

//    public ICollection<Employee> Subordinates { get; set; } = new List<Employee>();
//}