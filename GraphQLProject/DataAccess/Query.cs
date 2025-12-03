using GraphQLProject.DataAccess.DAO;
using GraphQLProject.DataAccess.Entiti;
using HotChocolate.Subscriptions;
using System.Threading.Tasks;

namespace GraphQLProject.DataAccess
{
    public class Query
    {
        public List<Employee> AllEmployeeOnly([Service] EmployeeRepository 
                employeeRepository) => employeeRepository.GetEmployees();
        public async Task <Employee> AllEmployeeWithDepartment([Service]
        EmployeeRepository employeeRepository, [Service]
        ITopicEventSender eventSender,int id)
        {
            Employee emp = employeeRepository.GetEmployeeById(id);
            await eventSender.SendAsync("ReturnedEmployee", emp);
            return emp;
        }
        public List<Department> AllDepartmentOnly([Service]
        DepartmentRepository departmentRepository) =>
            departmentRepository.GetAllDepartmentOnly();
        public List<Department> AllDepartmentWithEmployee([Service]
        DepartmentRepository departmentRepository)
            => departmentRepository.GetAllDepartmentsWithEmployee();
        
    }
}
