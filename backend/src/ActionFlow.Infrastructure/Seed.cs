using ActionFlow.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ActionFlow.Infrastructure;
public static class Seed {
    public static async Task InitializeAsync(ActionFlowDbContext db, UserManager<AppUser> users, string password) {
        await db.Database.MigrateAsync();
        foreach(var name in ActionFlow.Application.Permissions.All)
            if(!await db.Permissions.AnyAsync(x=>x.Name==name))
                db.Permissions.Add(new Permission{Name=name});
        var demo=await db.Organizations.FirstOrDefaultAsync(x=>x.Slug=="actionflow-demo");
        if(demo is not null) {
            demo.IsActive=true;
            var demoMembers=await db.OrganizationMembers.IgnoreQueryFilters()
                .Where(x=>x.OrganizationId==demo.Id&&x.DeletedAt==null).ToListAsync();
            demoMembers.ForEach(x=>x.IsActive=true);
        }
        await db.SaveChangesAsync();
        if (await db.Organizations.AnyAsync()) return;
        var org=new Organization{Name="ActionFlow Demo",Slug="actionflow-demo"}; db.Add(org);
        var user=new AppUser{Id=Guid.NewGuid(),UserName="admin@actionflow.local",Email="admin@actionflow.local",DisplayName="Administrador Demo",EmailConfirmed=true};
        var result=await users.CreateAsync(user,password); if(!result.Succeeded) throw new InvalidOperationException(string.Join("; ",result.Errors.Select(x=>x.Description)));
        db.Add(new OrganizationMember{OrganizationId=org.Id,UserId=user.Id,Role="Administrator"});
        var project=new Project{OrganizationId=org.Id,Code="DEMO-001",Name="Implantação ActionFlow",Description="Projeto demonstrativo",ManagerId=user.Id,StartDate=DateTime.UtcNow.Date,DueDate=DateTime.UtcNow.Date.AddDays(60),Budget=50000};
        project.Members.Add(new ProjectMember{OrganizationId=org.Id,UserId=user.Id,Role="Manager"}); project.ChangeStatus(ProjectStatus.Planned); project.ChangeStatus(ProjectStatus.Active);
        db.Add(project);
        var items=new[]{("Mapear processos",WorkItemStatus.Done,Priority.High),("Configurar equipes",WorkItemStatus.InProgress,Priority.High),("Validar indicadores",WorkItemStatus.ToDo,Priority.Medium),("Treinar usuários",WorkItemStatus.Backlog,Priority.Medium)};
        var pos=0; foreach(var item in items){var w=new WorkItem{OrganizationId=org.Id,ProjectId=project.Id,Project=project,Title=item.Item1,AssigneeId=item.Item2==WorkItemStatus.Backlog?null:user.Id,Priority=item.Item3,DueDate=DateTime.UtcNow.AddDays(10+pos*5),Weight=1,Position=pos++}; if(item.Item2!=WorkItemStatus.Backlog)w.ChangeStatus(item.Item2);db.Add(w);}
        var board=new KanbanBoard{OrganizationId=org.Id,ProjectId=project.Id}; var statuses=Enum.GetValues<WorkItemStatus>(); for(var i=0;i<statuses.Length;i++)board.Columns.Add(new KanbanColumn{OrganizationId=org.Id,Name=statuses[i].ToString(),Status=statuses[i],Position=i,WipLimit=statuses[i]==WorkItemStatus.InProgress?3:null}); db.Add(board);
        db.Add(new ActionPlan{OrganizationId=org.Id,ProjectId=project.Id,Title="Plano de adoção",Status=ActionPlanStatus.Draft,Items=[new(){OrganizationId=org.Id,What="Capacitar equipe",Why="Garantir adoção",Where="Online",WhenStart=DateTime.UtcNow,WhenEnd=DateTime.UtcNow.AddDays(14),Who="Equipe do projeto",How="Workshops",HowMuch=3000}]});
        db.Add(new Notification{OrganizationId=org.Id,UserId=user.Id,Type="Welcome",Title="Bem-vindo ao ActionFlow",Message="Seu ambiente de demonstração está pronto."});
        await db.SaveChangesAsync();
    }
}
