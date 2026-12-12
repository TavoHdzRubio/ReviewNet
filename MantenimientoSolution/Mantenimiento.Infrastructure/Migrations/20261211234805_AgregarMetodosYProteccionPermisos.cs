using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mantenimiento.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarMetodosYProteccionPermisos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Permission_ModuleId",
                table: "Permission");

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Permission",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "Permission",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSystem",
                table: "Permission",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MethodId",
                table: "Permission",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Permission",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Permission",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RequestMethod",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestMethod", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "RequestMethod",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "GET" },
                    { 2, "POST" },
                    { 3, "PUT" },
                    { 4, "PATCH" },
                    { 5, "DELETE" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Permission_CreatedBy",
                table: "Permission",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Permission_DeletedBy",
                table: "Permission",
                column: "DeletedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Permission_MethodId_Route",
                table: "Permission",
                columns: new[] { "MethodId", "Route" },
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Permission_ModuleId_Name",
                table: "Permission",
                columns: new[] { "ModuleId", "Name" },
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Permission_UpdatedBy",
                table: "Permission",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_RequestMethod_Name",
                table: "RequestMethod",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Permission_RequestMethod_MethodId",
                table: "Permission",
                column: "MethodId",
                principalTable: "RequestMethod",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Permission_User_CreatedBy",
                table: "Permission",
                column: "CreatedBy",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Permission_User_DeletedBy",
                table: "Permission",
                column: "DeletedBy",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Permission_User_UpdatedBy",
                table: "Permission",
                column: "UpdatedBy",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Permission_RequestMethod_MethodId",
                table: "Permission");

            migrationBuilder.DropForeignKey(
                name: "FK_Permission_User_CreatedBy",
                table: "Permission");

            migrationBuilder.DropForeignKey(
                name: "FK_Permission_User_DeletedBy",
                table: "Permission");

            migrationBuilder.DropForeignKey(
                name: "FK_Permission_User_UpdatedBy",
                table: "Permission");

            migrationBuilder.DropTable(
                name: "RequestMethod");

            migrationBuilder.DropIndex(
                name: "IX_Permission_CreatedBy",
                table: "Permission");

            migrationBuilder.DropIndex(
                name: "IX_Permission_DeletedBy",
                table: "Permission");

            migrationBuilder.DropIndex(
                name: "IX_Permission_MethodId_Route",
                table: "Permission");

            migrationBuilder.DropIndex(
                name: "IX_Permission_ModuleId_Name",
                table: "Permission");

            migrationBuilder.DropIndex(
                name: "IX_Permission_UpdatedBy",
                table: "Permission");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Permission");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "Permission");

            migrationBuilder.DropColumn(
                name: "IsSystem",
                table: "Permission");

            migrationBuilder.DropColumn(
                name: "MethodId",
                table: "Permission");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Permission");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Permission");

            migrationBuilder.CreateIndex(
                name: "IX_Permission_ModuleId",
                table: "Permission",
                column: "ModuleId");
        }
    }
}
