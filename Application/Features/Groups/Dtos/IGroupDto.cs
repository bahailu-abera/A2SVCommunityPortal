namespace Application.Features.Groups.Dtos
{
    public interface IGroupDto
    {
        public string Name { get; set; }

        public long DivisionId { get; set; }
    }
}
