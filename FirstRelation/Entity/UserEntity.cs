namespace FirstRelation.Entity
{
    public class UserEntity
    {
        public string UserName { get; set; }
        public string Email { get; set; }

        // Relational
        public List<PostEntity> Posts { get; set; }
    }
}
