using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalSystem.Migrations
{
    /// <inheritdoc />
    public partial class TheDataMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Doctors (Name, Iamge, Specialization) values ('Evelyn Scandroot', 'doctor1.jpg', 'Surgeon');insert into Doctors (Name, Iamge, Specialization) values ('Jobyna Lillico', 'doctor2.jpg', 'Neurologist');insert into Doctors (Name, Iamge, Specialization) values ('Lorrie Eighteen', 'doctor3.jpg', 'Cardiologist');insert into Doctors (Name, Iamge, Specialization) values ('Eugene Toland', 'doctor4.jpg', 'Dermatologist');insert into Doctors (Name, Iamge, Specialization) values ('Harriet Chessil', 'doctor5.jpg', 'Dintest');insert into Doctors (Name, Iamge, Specialization) values ('Ryann Dally', 'doctor6.jpg', 'Nurse');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Delete  From Doctors");
        }
    }
}
