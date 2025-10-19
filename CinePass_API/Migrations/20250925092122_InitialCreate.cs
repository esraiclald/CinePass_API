using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinePass_API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Genders",
                columns: table => new
                {
                    genderID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    gender = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genders", x => x.genderID);
                });

            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    genreID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.genreID);
                });

            migrationBuilder.CreateTable(
                name: "Halls",
                columns: table => new
                {
                    hall_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Halls", x => x.hall_ID);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    movieID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    duration = table.Column<byte>(type: "tinyint", nullable: true),
                    createdAt = table.Column<DateOnly>(type: "date", nullable: false),
                    posterURL = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.movieID);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    roleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.roleID);
                });

            migrationBuilder.CreateTable(
                name: "Seats",
                columns: table => new
                {
                    seatID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    row = table.Column<int>(type: "int", nullable: false),
                    hall_ID = table.Column<int>(type: "int", nullable: false),
                    hall_ID1 = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seats", x => x.seatID);
                    table.ForeignKey(
                        name: "FK_Seats_Halls_hall_ID1",
                        column: x => x.hall_ID1,
                        principalTable: "Halls",
                        principalColumn: "hall_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MovieGenres",
                columns: table => new
                {
                    movieID = table.Column<int>(type: "int", nullable: false),
                    genreID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieGenres", x => new { x.movieID, x.genreID });
                    table.ForeignKey(
                        name: "FK_MovieGenres_Genres_genreID",
                        column: x => x.genreID,
                        principalTable: "Genres",
                        principalColumn: "genreID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovieGenres_Movies_movieID",
                        column: x => x.movieID,
                        principalTable: "Movies",
                        principalColumn: "movieID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Showtimes",
                columns: table => new
                {
                    showtimeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    startTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    movieID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    movieID1 = table.Column<int>(type: "int", nullable: false),
                    hall_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    hall_ID1 = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Showtimes", x => x.showtimeID);
                    table.ForeignKey(
                        name: "FK_Showtimes_Halls_hall_ID1",
                        column: x => x.hall_ID1,
                        principalTable: "Halls",
                        principalColumn: "hall_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Showtimes_Movies_movieID1",
                        column: x => x.movieID1,
                        principalTable: "Movies",
                        principalColumn: "movieID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    userGUID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    surname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    passwordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    genderID = table.Column<int>(type: "int", nullable: false),
                    phoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    dateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    roleID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.userGUID);
                    table.ForeignKey(
                        name: "FK_Users_Genders_genderID",
                        column: x => x.genderID,
                        principalTable: "Genders",
                        principalColumn: "genderID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Users_Roles_roleID",
                        column: x => x.roleID,
                        principalTable: "Roles",
                        principalColumn: "roleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    ticketGUID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    purchaseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    showtimeID = table.Column<int>(type: "int", nullable: false),
                    seatID = table.Column<int>(type: "int", nullable: false),
                    userID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.ticketGUID);
                    table.ForeignKey(
                        name: "FK_Tickets_Seats_seatID",
                        column: x => x.seatID,
                        principalTable: "Seats",
                        principalColumn: "seatID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tickets_Showtimes_showtimeID",
                        column: x => x.showtimeID,
                        principalTable: "Showtimes",
                        principalColumn: "showtimeID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tickets_Users_userID",
                        column: x => x.userID,
                        principalTable: "Users",
                        principalColumn: "userGUID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovieGenres_genreID",
                table: "MovieGenres",
                column: "genreID");

            migrationBuilder.CreateIndex(
                name: "IX_Seats_hall_ID1",
                table: "Seats",
                column: "hall_ID1");

            migrationBuilder.CreateIndex(
                name: "IX_Showtimes_hall_ID1",
                table: "Showtimes",
                column: "hall_ID1");

            migrationBuilder.CreateIndex(
                name: "IX_Showtimes_movieID1",
                table: "Showtimes",
                column: "movieID1");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_seatID",
                table: "Tickets",
                column: "seatID");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_showtimeID",
                table: "Tickets",
                column: "showtimeID");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_userID",
                table: "Tickets",
                column: "userID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_genderID",
                table: "Users",
                column: "genderID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_roleID",
                table: "Users",
                column: "roleID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovieGenres");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Genres");

            migrationBuilder.DropTable(
                name: "Seats");

            migrationBuilder.DropTable(
                name: "Showtimes");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Halls");

            migrationBuilder.DropTable(
                name: "Movies");

            migrationBuilder.DropTable(
                name: "Genders");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
