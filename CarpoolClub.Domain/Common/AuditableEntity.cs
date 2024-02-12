namespace CarpoolClub.Domain.Common;
public class AuditableEntity : BaseEntity
{
    public virtual Guid CreatedBy { get; set; }
    public virtual DateTime CreatedDate { get; set; }
    public virtual Guid? LastModifiedBy { get; set; }
    public virtual DateTime? LastModifiedDate { get; set; }
    public virtual bool IsDeleted { get; set; }
    public virtual Guid? DeletedBy { get; set; }
    public virtual DateTime? DeletedDate { get; set; }
}
