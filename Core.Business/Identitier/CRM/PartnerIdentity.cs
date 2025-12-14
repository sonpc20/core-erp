using Core.Business.Entities;

namespace Core.Business.Identitier.CRM
{
    public class PartnerIdentity : IdentityCode<PartnerIdentity>
    {
        protected override ObjectType ObjectType => ObjectType.Partner;
    }
}