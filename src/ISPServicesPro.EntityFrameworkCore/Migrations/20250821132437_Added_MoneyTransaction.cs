using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ISPServicesPro.Migrations
{
    /// <inheritdoc />
    public partial class Added_MoneyTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppMoneyTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Value = table.Column<double>(type: "float", nullable: false),
                    CreditBefore = table.Column<double>(type: "float", nullable: false),
                    CreditAfter = table.Column<double>(type: "float", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SmsStatus = table.Column<bool>(type: "bit", nullable: false),
                    Msg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FundingMethodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppMoneyTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppMoneyTransactions_AppFundingMethods_FundingMethodId",
                        column: x => x.FundingMethodId,
                        principalTable: "AppFundingMethods",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AppMoneyTransactions_AppPeople_PersonId",
                        column: x => x.PersonId,
                        principalTable: "AppPeople",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppMoneyTransactions_FundingMethodId",
                table: "AppMoneyTransactions",
                column: "FundingMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_AppMoneyTransactions_PersonId",
                table: "AppMoneyTransactions",
                column: "PersonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppMoneyTransactions");
        }
    }
}
