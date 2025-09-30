namespace WebApplication1.ViewModels
{
    public class DepartmentwithDetailsVM
    {
        public string Name { get; set; }
        public string Manager { get; set; }
        public int StudntCount { get; set; }
        public int InstructorsCount { get; set; }
        public List<string> InstructorsNames { get; set; }
        public List<string> StudentsNames { get; set; }
        public string CustomMsg { get; set; }


    }
}
