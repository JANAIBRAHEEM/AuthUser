namespace AuthUser.Models
{
    public class CreateServiceDto
    {


        public string ServiceName { get; set; } = null!;

        public double Serviceprice { get; set; }

        public string Servicedescription { get; set; } = null!;
        public int UserId { get; set; } // المستخدم الذي أضاف الخدمة
    }
}
