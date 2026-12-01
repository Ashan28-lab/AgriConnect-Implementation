namespace StudentProjectApi.DTOs;

public class ProjectCreateDto
{
    public string ProjectId{get;set;}=string.Empty;
    public string Description{get;set;}=string.Empty;
    public string Title{get;set;}=string.Empty;

}

public class ProjectResponseDto
{
    public string Title{get;set;}=string.Empty;
    public string Description{get;set;}=string.Empty;
    public int LecturerId {get;set;}
    public DateTime CreateAt{get;set;}=DateTime.UtcNow;


}

public class AssignmentResponseDto
{
    public int Id{get;set;}
    public string StudentName{get;set;}=string.Empty;
    public int StudentId {get;set;}
    public string Status {get;set;}=string.Empty;
    public DateTime AssignedAt {get;set;}
    
}
public class AssignStudentDto
{
   public int StudentId {get;set;}
 
}

public class UpdateStatusDto
{
    public string Status {get;set;}=string.Empty;

}



