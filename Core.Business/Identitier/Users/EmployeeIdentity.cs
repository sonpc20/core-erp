using Core.Business.Entities;

namespace Core.Business.Identitier.Users
{
    public class EmployeeIdentity : IdentityCode<EmployeeIdentity>
    {
        protected override ObjectType ObjectType => ObjectType.Employee;
    }
}