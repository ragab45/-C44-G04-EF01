namespace Demo
{
    #region Demo

    
    internal class Program
    {
        public class Topic
        {
            public int ID { get; set; }
            public string? Name { get; set; }
        }
    }
    public class Course
    {
        public int ID { get; set; }
        public int? Duration { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Top_ID { get; set; }
    }
    public class CourseInst
    {
        public int ID { get; set; }            // surrogate PK
        public int? inst_ID { get; set; }
        public int? Course_ID { get; set; }
        public int? evaluate { get; set; }
    }
    #endregion
}
