namespace Hospital.Models
{
    public class Payroll
    {
        public int Id { get; set; }
        public ApplicationUser EmployeeId { get; set; }
        public int Salary { get; set; }
        public int NetSalary { get; set; }
        public int HourlySalary { get; set; }
        public int BonusSalary { get; set; }
        public int Compensation { get; set; }
        public string AccountNumber { get; set; }
    }
}