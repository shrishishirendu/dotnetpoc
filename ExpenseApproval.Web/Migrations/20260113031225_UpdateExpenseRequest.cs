using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseApproval.Web.Migrations
{
    /// <inheritdoc />
    public partial class UpdateExpenseRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExpenseRequests_AspNetUsers_DecisionById",
                table: "ExpenseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ExpenseRequests_AspNetUsers_OwnerId",
                table: "ExpenseRequests");

            migrationBuilder.DropIndex(
                name: "IX_ExpenseRequests_DecisionById",
                table: "ExpenseRequests");

            migrationBuilder.DropIndex(
                name: "IX_ExpenseRequests_OwnerId",
                table: "ExpenseRequests");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "ExpenseRequests");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "ExpenseRequests");

            migrationBuilder.DropColumn(
                name: "DecisionById",
                table: "ExpenseRequests");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ExpenseRequests",
                type: "TEXT",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "ExpenseRequests",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SpentOnDate",
                table: "ExpenseRequests",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.AddColumn<string>(
                name: "ApproverUserId",
                table: "ExpenseRequests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecisionComment",
                table: "ExpenseRequests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerUserId",
                table: "ExpenseRequests",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseRequests_ApproverUserId",
                table: "ExpenseRequests",
                column: "ApproverUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseRequests_OwnerUserId",
                table: "ExpenseRequests",
                column: "OwnerUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExpenseRequests_AspNetUsers_ApproverUserId",
                table: "ExpenseRequests",
                column: "ApproverUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExpenseRequests_AspNetUsers_OwnerUserId",
                table: "ExpenseRequests",
                column: "OwnerUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExpenseRequests_AspNetUsers_ApproverUserId",
                table: "ExpenseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ExpenseRequests_AspNetUsers_OwnerUserId",
                table: "ExpenseRequests");

            migrationBuilder.DropIndex(
                name: "IX_ExpenseRequests_ApproverUserId",
                table: "ExpenseRequests");

            migrationBuilder.DropIndex(
                name: "IX_ExpenseRequests_OwnerUserId",
                table: "ExpenseRequests");

            migrationBuilder.DropColumn(
                name: "ApproverUserId",
                table: "ExpenseRequests");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                table: "ExpenseRequests");

            migrationBuilder.DropColumn(
                name: "SpentOnDate",
                table: "ExpenseRequests");

            migrationBuilder.DropColumn(
                name: "DecisionComment",
                table: "ExpenseRequests");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ExpenseRequests",
                type: "TEXT",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "ExpenseRequests",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "TEXT")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "ExpenseRequests",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OwnerId",
                table: "ExpenseRequests",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DecisionById",
                table: "ExpenseRequests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseRequests_DecisionById",
                table: "ExpenseRequests",
                column: "DecisionById");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseRequests_OwnerId",
                table: "ExpenseRequests",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExpenseRequests_AspNetUsers_DecisionById",
                table: "ExpenseRequests",
                column: "DecisionById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExpenseRequests_AspNetUsers_OwnerId",
                table: "ExpenseRequests",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
