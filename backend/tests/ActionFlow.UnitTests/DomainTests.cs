using ActionFlow.Domain;
using FluentAssertions;
namespace ActionFlow.UnitTests;
public class DomainTests {
 [Fact] public void Activation_requires_context(){var p=new Project{OrganizationId=Guid.NewGuid(),Code="P",Name="P"};p.ChangeStatus(ProjectStatus.Planned);Action act=()=>p.ChangeStatus(ProjectStatus.Active);act.Should().Throw<DomainException>();}
 [Fact] public void Cancellation_requires_reason(){var p=new Project{OrganizationId=Guid.NewGuid(),Code="P",Name="P"};Action act=()=>p.ChangeStatus(ProjectStatus.Cancelled);act.Should().Throw<DomainException>();}
 [Fact] public void Progress_is_weighted(){var p=new Project{OrganizationId=Guid.NewGuid(),Code="P",Name="P"};var w=new WorkItem{OrganizationId=p.OrganizationId,ProjectId=p.Id,Title="A",AssigneeId=Guid.NewGuid(),Weight=3};w.ChangeStatus(WorkItemStatus.Done);p.WorkItems.Add(w);p.WorkItems.Add(new(){OrganizationId=p.OrganizationId,ProjectId=p.Id,Title="B",Weight=1});p.Progress().Should().Be(75);}
 [Fact] public void Start_requires_assignee(){var w=new WorkItem{OrganizationId=Guid.NewGuid(),ProjectId=Guid.NewGuid(),Title="A"};Action act=()=>w.ChangeStatus(WorkItemStatus.InProgress);act.Should().Throw<DomainException>();}
}
