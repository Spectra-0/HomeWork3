using System;

public interface ISalaryCalculator
{
    double Calculate(double baseSalary);
}

public class PermanentSalaryCalculator : ISalaryCalculator
{
    public double Calculate(double baseSalary)
    {
        return baseSalary * 1.2;
    }
}

public class ContractSalaryCalculator : ISalaryCalculator
{
    public double Calculate(double baseSalary)
    {
        return baseSalary * 1.1;
    }
}

public class InternSalaryCalculator : ISalaryCalculator
{
    public double Calculate(double baseSalary)
    {
        return baseSalary * 0.8;
    }
}

public class Employee
{
    public string Name { get; set; }
    public double BaseSalary { get; set; }
    public ISalaryCalculator SalaryCalculator { get; set; }
}

public class EmployeeSalaryCalculator
{
    public double CalculateSalary(Employee employee)
    {
        return employee.SalaryCalculator.Calculate(employee.BaseSalary);
    }
}
