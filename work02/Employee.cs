namespace work02
{
    public abstract class Employee
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public abstract double GetExtraIncome();
        public override string ToString() => $"{Id} - {FullName}";
    }

    public class PermanentEmployee : Employee
    {
        public double Salary { get; set; }
        public override double GetExtraIncome() => Salary * 1.2;
        public override string ToString() => $"{base.ToString()} (ประจำ) เงินเดือน: {Salary:N2} - รายได้พิเศษ: {GetExtraIncome():N2}";
    }

    public class PartTimeEmployee : Employee
    {
        public double DailyWage { get; set; }
        public override double GetExtraIncome() => DailyWage * 5;
        public override string ToString() => $"{base.ToString()} (พาร์ทไทม์) ค่าจ้าง/วัน: {DailyWage:N2} - รายได้พิเศษ: {GetExtraIncome():N2}";
    }
}
