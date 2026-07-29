using ActionFlow.Domain;
using FluentAssertions;
namespace ActionFlow.UnitTests;
public class DomainTests {
 [Fact] public void Activation_requires_context(){var p=new Project{OrganizationId=Guid.NewGuid(),Code="P",Name="P"};p.ChangeStatus(ProjectStatus.Planned);Action act=()=>p.ChangeStatus(ProjectStatus.Active);act.Should().Throw<DomainException>();}
 [Fact] public void Cancellation_requires_reason(){var p=new Project{OrganizationId=Guid.NewGuid(),Code="P",Name="P"};Action act=()=>p.ChangeStatus(ProjectStatus.Cancelled);act.Should().Throw<DomainException>();}
 [Fact] public void Progress_is_weighted(){var p=new Project{OrganizationId=Guid.NewGuid(),Code="P",Name="P"};var w=new WorkItem{OrganizationId=p.OrganizationId,ProjectId=p.Id,Title="A",AssigneeId=Guid.NewGuid(),Weight=3};w.ChangeStatus(WorkItemStatus.Done);p.WorkItems.Add(w);p.WorkItems.Add(new(){OrganizationId=p.OrganizationId,ProjectId=p.Id,Title="B",Weight=1});p.Progress().Should().Be(75);}
 [Fact] public void Start_requires_assignee(){var w=new WorkItem{OrganizationId=Guid.NewGuid(),ProjectId=Guid.NewGuid(),Title="A"};Action act=()=>w.ChangeStatus(WorkItemStatus.InProgress);act.Should().Throw<DomainException>();}
 [Fact] public void Draft_can_be_cancelled_with_justification(){var p=NewProject();p.ChangeStatus(ProjectStatus.Cancelled,"No longer viable");p.Status.Should().Be(ProjectStatus.Cancelled);}
 [Fact] public void Cancelled_project_reopens_as_draft(){var p=NewProject();p.ChangeStatus(ProjectStatus.Cancelled,"No longer viable");p.Reopen("Scope approved");p.Status.Should().Be(ProjectStatus.Draft);}
 [Fact] public void Completed_project_reopens_as_active(){var p=ActivatableProject();p.ChangeStatus(ProjectStatus.Planned);p.ChangeStatus(ProjectStatus.Active);p.ChangeStatus(ProjectStatus.Completed);p.Reopen("More work required");p.Status.Should().Be(ProjectStatus.Active);}
 [Fact] public void Reopen_requires_justification(){var p=NewProject();p.ChangeStatus(ProjectStatus.Cancelled,"No longer viable");Action act=()=>p.Reopen(" ");act.Should().Throw<DomainException>();}
 [Fact] public void Archived_project_cannot_be_reopened(){var p=NewProject();p.ChangeStatus(ProjectStatus.Cancelled,"No longer viable");p.ChangeStatus(ProjectStatus.Archived);Action act=()=>p.Reopen("New evidence");act.Should().Throw<DomainException>();}
 [Fact] public void Planned_project_cannot_skip_to_completed(){var p=NewProject();p.ChangeStatus(ProjectStatus.Planned);Action act=()=>p.ChangeStatus(ProjectStatus.Completed);act.Should().Throw<DomainException>();}
 [Fact] public void Activation_succeeds_with_required_context(){var p=ActivatableProject();p.ChangeStatus(ProjectStatus.Planned);p.ChangeStatus(ProjectStatus.Active);p.Status.Should().Be(ProjectStatus.Active);}
 [Fact] public void Completion_rejects_unresolved_mandatory_work(){var p=ActivatableProject();p.WorkItems.Add(new(){OrganizationId=p.OrganizationId,ProjectId=p.Id,Title="Required",Required=true});p.ChangeStatus(ProjectStatus.Planned);p.ChangeStatus(ProjectStatus.Active);Action act=()=>p.ChangeStatus(ProjectStatus.Completed);act.Should().Throw<DomainException>();}
 [Fact] public void Suspended_project_can_return_to_active(){var p=ActivatableProject();p.ChangeStatus(ProjectStatus.Planned);p.ChangeStatus(ProjectStatus.Active);p.ChangeStatus(ProjectStatus.Suspended);p.ChangeStatus(ProjectStatus.Active);p.Status.Should().Be(ProjectStatus.Active);}
 private static Project NewProject()=>new(){OrganizationId=Guid.NewGuid(),Code="P",Name="Project"};
 private static Project ActivatableProject(){var p=NewProject();p.ManagerId=Guid.NewGuid();p.StartDate=DateTime.UtcNow;p.DueDate=DateTime.UtcNow.AddDays(1);p.Members.Add(new(){OrganizationId=p.OrganizationId,ProjectId=p.Id,UserId=p.ManagerId.Value,Role="Manager"});return p;}
}
