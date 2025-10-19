using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUserPlayHistoryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "PlaylistSongs",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "SongAlternativeTitles",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Playlists",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Playlists",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Playlists",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Playlists",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Playlists",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.CreateTable(
                name: "UserPlayHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SongId = table.Column<int>(type: "int", nullable: false),
                    PlayedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPlayHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPlayHistories_Songs_SongId",
                        column: x => x.SongId,
                        principalTable: "Songs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserPlayHistories_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserPlayHistories_SongId",
                table: "UserPlayHistories",
                column: "SongId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPlayHistories_UserId_SongId_PlayedAt",
                table: "UserPlayHistories",
                columns: new[] { "UserId", "SongId", "PlayedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserPlayHistories");

            migrationBuilder.InsertData(
                table: "Artists",
                columns: new[] { "Id", "ActiveEnd", "ActiveStart", "BandName", "Birthday", "FirstName", "ImageUrl", "LastName", "Location", "StageName", "Type" },
                values: new object[,]
                {
                    { 1, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2014), null, new DateTime(1992, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quantavious", "artists_photo/young-nudy.jpg", "Thomas", "Atlanta, Georgia", "Young Nudy", "person" },
                    { 2, new DateTime(1996, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1988), null, new DateTime(1971, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tupac", "artists_photo/2pac.jpg", "Shakur", "New York, NY", "2Pac", "person" },
                    { 3, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2014), null, new DateTime(1996, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Daniel", "artists_photo/6ix9ine.jpg", "Hernandez", "Brooklyn, NY", "6ix9ine", "person" },
                    { 4, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2013), null, new DateTime(1992, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shéyaa", "artists_photo/21-savage.jpg", "Bin Abraham-Joseph", "Atlanta, Georgia", "21 Savage", "person" },
                    { 5, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2005), null, new DateTime(1985, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Adam", "artists_photo/adam-port.jpg", "Port", "Berlin, Germany", "Adam Port", "person" },
                    { 6, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2020), null, new DateTime(1998, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Adelin", "artists_photo/adelinmm.jpg", "Moldovan", "Romania", "AdelinMM", "person" },
                    { 7, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2019), null, new DateTime(1996, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ami", "artists_photo/ami.jpg", "Munteanu", "Romania", "AMI", "person" },
                    { 8, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2018), null, new DateTime(1997, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Amice", "artists_photo/amice.jpg", "Popescu", "Romania", "Amice", "person" },
                    { 9, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2007), null, new DateTime(1988, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Darold", "artists_photo/asap-ferg.jpg", "Ferguson Jr.", "Harlem, NY", "A$AP Ferg", "person" },
                    { 10, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2007), null, new DateTime(1988, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rakim", "artists_photo/asap-rocky.jpg", "Mayers", "Harlem, NY", "A$AP Rocky", "person" },
                    { 11, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2017), null, new DateTime(1997, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Johnathan", "artists_photo/blueface.jpg", "Porter", "Los Angeles, CA", "Blueface", "person" },
                    { 12, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2019), null, new DateTime(1999, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Benjamin", "artists_photo/bnyx.jpg", "York", "USA", "BNYX®", "person" },
                    { 13, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1998), null, new DateTime(1974, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Catalin", "artists_photo/cheloo.jpg", "Alexe", "Bucharest, Romania", "Cheloo", "person" },
                    { 14, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2017), null, new DateTime(1998, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Frank", "artists_photo/comethazine.jpg", "Childress", "St. Louis, MO", "Comethazine", "person" },
                    { 15, new DateTime(2022, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1987), null, new DateTime(1963, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Artis Leon", "artists_photo/coolio.jpg", "Ivey Jr.", "Monessen, PA", "Coolio", "person" },
                    { 16, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2005), null, new DateTime(1975, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Costel", "artists_photo/costel-biju.jpg", "Biju", "Romania", "Costel Biju", "person" },
                    { 17, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2020), null, new DateTime(2001, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danny", "artists_photo/dadanny.jpg", "Rodriguez", "USA", "dadanny", "person" },
                    { 18, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2016), null, new DateTime(1992, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Daniel", "artists_photo/dani-mocanu.jpg", "Mocanu", "Romania", "Dani Mocanu", "person" },
                    { 19, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2019), null, new DateTime(2001, 7, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bobby", "artists_photo/destroy-lonely.jpg", "Sandimanie III", "Atlanta, Georgia", "Destroy Lonely", "person" },
                    { 20, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1985), null, new DateTime(1965, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Andre", "artists_photo/dr-dre.jpg", "Young", "Compton, CA", "Dr. Dre", "person" },
                    { 21, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2006), null, new DateTime(1986, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aubrey", "artists_photo/drake.jpg", "Graham", "Toronto, Canada", "Drake", "person" },
                    { 22, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2000), null, new DateTime(1970, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ducu", "artists_photo/ducu-bertzi.jpg", "Bertzi", "Romania", "Ducu Bertzi", "person" },
                    { 23, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2004), null, new DateTime(1991, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Edward", "artists_photo/ed-sheeran.jpg", "Sheeran", "Halifax, England", "Ed Sheeran", "person" },
                    { 24, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1988), null, new DateTime(1972, 10, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marshall", "artists_photo/eminem.jpg", "Mathers III", "Detroit, Michigan", "Eminem", "person" },
                    { 25, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1992), null, new DateTime(1979, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Florin", "artists_photo/florin-salam.jpg", "Salam", "Bucharest, Romania", "Florin Salam", "person" },
                    { 26, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2010), null, new DateTime(1983, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nayvadius", "artists_photo/future.jpg", "Wilburn", "Atlanta, Georgia", "Future", "person" },
                    { 27, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1985), null, new DateTime(1965, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "George", "artists_photo/george-hora.jpg", "Hora", "Romania", "George Hora", "person" },
                    { 28, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2018), null, new DateTime(1999, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Teejae", "artists_photo/glockboyz-teejaee.jpg", "Johnson", "Detroit, Michigan", "Glockboyz Teejaee", "person" },
                    { 29, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2019), null, new DateTime(1999, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gloria", "artists_photo/glorilla.jpg", "Woods", "Memphis, Tennessee", "GloRilla", "person" },
                    { 30, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1986), null, new DateTime(1969, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "O'Shea", "artists_photo/ice-cube.jpg", "Jackson Sr.", "Los Angeles, CA", "Ice Cube", "person" },
                    { 31, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2007), null, new DateTime(1985, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jermaine", "artists_photo/j-cole.jpg", "Cole", "Fayetteville, NC", "J. Cole", "person" },
                    { 32, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2016), null, new DateTime(1996, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kim", "artists_photo/jennie.jpg", "Jennie", "Seoul, South Korea", "JENNIE", "person" },
                    { 33, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2005), null, new DateTime(1987, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kamelia", "artists_photo/kamelia.jpg", "Vladimirova", "Bulgaria", "Kamelia", "person" },
                    { 34, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2004), null, new DateTime(1987, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kendrick", "artists_photo/kendrick-lamar.jpg", "Duckworth", "Compton, CA", "Kendrick Lamar", "person" },
                    { 35, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2003), null, new DateTime(1984, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Scott", "artists_photo/kid-cudi.jpg", "Mescudi", "Cleveland, Ohio", "Kid Cudi", "person" },
                    { 36, new DateTime(2020, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2018), null, new DateTime(1994, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dayvon", "artists_photo/king-von.jpg", "Bennett", "Chicago, Illinois", "King Von", "person" },
                    { 37, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1990), null, new DateTime(1960, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Larry", "artists_photo/l-v.jpg", "Sanders", "Los Angeles, CA", "L.V.", "person" },
                    { 38, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2010), null, new DateTime(1988, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lazar", "artists_photo/lazar.jpg", "Popescu", "Romania", "Lazar", "person" },
                    { 39, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2017), null, new DateTime(1994, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dominique", "artists_photo/lil-baby.jpg", "Jones", "Atlanta, Georgia", "Lil Baby", "person" },
                    { 40, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2019), null, new DateTime(2005, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Matthew", "artists_photo/lil-mabu.jpg", "DeLuca", "New York, NY", "Lil Mabu", "person" },
                    { 41, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2010), null, new DateTime(1995, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Symere", "artists_photo/lil-uzi-vert.jpg", "Woods", "Philadelphia, PA", "Lil Uzi Vert", "person" },
                    { 42, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2015), null, new DateTime(1997, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miles", "artists_photo/lil-yachty.jpg", "McCollum", "Mableton, Georgia", "Lil Yachty", "person" },
                    { 43, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2015), null, new DateTime(1999, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lily-Rose", "artists_photo/lily-rose-depp.jpg", "Depp", "Paris, France", "Lily Rose Depp", "person" },
                    { 44, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2009), null, new DateTime(1993, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Leland", "artists_photo/metro-boomin.jpg", "Wayne", "St. Louis, MO", "Metro Boomin", "person" },
                    { 45, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2012), null, new DateTime(1991, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "DeMario", "artists_photo/moneybagg-yo.jpg", "White Jr.", "Memphis, Tennessee", "Moneybagg Yo", "person" },
                    { 46, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1970), null, new DateTime(1952, 9, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nile", "artists_photo/nile-rodgers.jpg", "Rodgers", "New York, NY", "Nile Rodgers", "person" },
                    { 47, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2018), null, new DateTime(2002, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bryson", "artists_photo/nle-choppa.jpg", "Potts", "Memphis, Tennessee", "NLE Choppa", "person" },
                    { 48, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2008), null, new DateTime(1991, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kiari", "artists_photo/offset.jpg", "Cephus", "Lawrenceville, Georgia", "Offset", "person" },
                    { 49, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2019), null, new DateTime(2000, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marcus", "artists_photo/onfully.jpg", "Fuller", "Detroit, Michigan", "OnFully", "person" },
                    { 50, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2015), null, new DateTime(1990, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Orso", "artists_photo/orso.jpg", "Mueller", "Berlin, Germany", "Orso", "person" },
                    { 51, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1992), null, new DateTime(1973, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pharrell", "artists_photo/pharrell-williams.jpg", "Williams", "Virginia Beach, VA", "Pharrell Williams", "person" },
                    { 52, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1970), null, new DateTime(1951, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Philip", "artists_photo/phil-collins.jpg", "Collins", "London, England", "Phil Collins", "person" },
                    { 53, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2001), null, new DateTime(1981, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Armando", "artists_photo/pitbull.jpg", "Perez", "Miami, Florida", "Pitbull", "person" },
                    { 54, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2011), null, new DateTime(1996, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jordan", "artists_photo/playboi-carti.jpg", "Carter", "Atlanta, Georgia", "Playboi Carti", "person" },
                    { 55, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2013), null, new DateTime(1995, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Austin", "artists_photo/post-malone.jpg", "Post", "Syracuse, NY", "Post Malone", "person" },
                    { 56, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1997), null, new DateTime(1978, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragos", "artists_photo/puya.jpg", "Gardescu", "Bucharest, Romania", "Puya", "person" },
                    { 57, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2008), null, new DateTime(1991, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quavious", "artists_photo/quavo.jpg", "Marshall", "Athens, Georgia", "Quavo", "person" },
                    { 58, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2020), null, new DateTime(2001, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alex", "artists_photo/resentvul.jpg", "Resentvul", "Romania", "Resentvul", "person" },
                    { 59, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2018), null, new DateTime(1998, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rio", "artists_photo/rio-da-yung-og.jpg", "Johnson", "Flint, Michigan", "Rio Da Yung Og", "person" },
                    { 60, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2002), null, new DateTime(1979, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rodney", "artists_photo/rocko.jpg", "Hill Jr.", "Atlanta, Georgia", "Rocko", "person" },
                    { 61, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2013), null, new DateTime(1996, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stokeley", "artists_photo/ski-mask-the-slump-god.jpg", "Goulbourne", "Fort Lauderdale, FL", "Ski Mask The Slump God", "person" },
                    { 62, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2016), null, new DateTime(1992, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", "artists_photo/stryv.jpg", "Stryv", "Berlin, Germany", "Stryv", "person" },
                    { 63, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2017), null, new DateTime(1996, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Khalick", "artists_photo/stunna-4-vegas.jpg", "Caldwell", "Salisbury, NC", "Stunna 4 Vegas", "person" },
                    { 64, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2018), null, new DateTime(1996, 4, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Summer", "artists_photo/summer-walker.jpg", "Walker", "Atlanta, Georgia", "Summer Walker", "person" },
                    { 65, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2020), null, new DateTime(2002, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tana", "artists_photo/tana.jpg", "Rodriguez", "USA", "tana", "person" },
                    { 66, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2016), null, new DateTime(1994, 3, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Terry", "artists_photo/tee-grizzley.jpg", "Wallace Jr.", "Detroit, Michigan", "Tee Grizzley", "person" },
                    { 67, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2015), null, new DateTime(1988, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marcus", "artists_photo/the-godfather.jpg", "Thompson", "Detroit, Michigan", "The Godfather", "person" },
                    { 68, new DateTime(1997, 3, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1992), null, new DateTime(1972, 5, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Christopher", "artists_photo/the-notorious-b-i-g.jpg", "Wallace", "Brooklyn, NY", "The Notorious B.I.G.", "person" },
                    { 69, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2010), null, new DateTime(1990, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Abel", "artists_photo/the-weeknd.jpg", "Tesfaye", "Toronto, Canada", "The Weeknd", "person" },
                    { 70, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2008), null, new DateTime(1991, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jacques", "artists_photo/travis-scott.jpg", "Webster II", "Houston, Texas", "Travis Scott", "person" },
                    { 71, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2018), null, new DateTime(1994, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Trevor", "artists_photo/trevor-daniel.jpg", "Daniel Neill", "Houston, Texas", "Trevor Daniel", "person" },
                    { 72, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2007), null, new DateTime(1991, 3, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tyler", "artists_photo/tyler-the-creator.jpg", "Okonma", "Ladera Heights, CA", "Tyler, The Creator", "person" },
                    { 73, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2018), null, new DateTime(1999, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ciprian", "artists_photo/tzanca-uraganu.jpg", "Nemes", "Romania", "Tzanca Uraganu", "person" },
                    { 74, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2005), null, new DateTime(1987, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cameron", "artists_photo/wiz-khalifa.jpg", "Thomaz", "Minot, ND", "Wiz Khalifa", "person" },
                    { 75, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2017), null, new DateTime(2000, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Noah", "artists_photo/yeat.jpg", "Smith", "Irvine, CA", "Yeat", "person" },
                    { 76, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2019), null, new DateTime(1999, 4, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jaylien", "artists_photo/yn-jay.jpg", "Wesley", "Detroit, Michigan", "YN Jay", "person" },
                    { 77, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2016), null, new DateTime(1999, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jamell", "artists_photo/ynw-melly.jpg", "Demons", "Gifford, FL", "YNW Melly", "person" },
                    { 78, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2011), null, new DateTime(1991, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jeffery", "artists_photo/young-thug.jpg", "Williams", "Atlanta, Georgia", "Young Thug", "person" },
                    { 79, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2019), null, new DateTime(2002, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Christopher", "artists_photo/yvngxchris.jpg", "Young", "USA", "yvngxchris", "person" },
                    { 80, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2013), null, new DateTime(1991, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Willie", "artists_photo/fetty-wap.jpg", "Maxwell II", "Paterson, NJ", "Fetty Wap", "person" },
                    { 81, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2011), "Ayo & Teo", null, null, "artists_photo/ayo-and-teo-band.jpg", null, "Ann Arbor, Michigan", null, "band" },
                    { 82, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1991), "Blackstreet", null, null, "artists_photo/blackstreet-band.jpg", null, "New York, NY", null, "band" },
                    { 83, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2021), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1993), "Daft Punk", null, null, "artists_photo/daft-punk-band.jpg", null, "Paris, France", null, "band" },
                    { 84, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1999), "G-Unit", null, null, "artists_photo/g-unit-band.jpg", null, "Queens, NY", null, "band" },
                    { 85, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1995), "Grits", null, null, "artists_photo/grits-band.jpg", null, "Nashville, TN", null, "band" },
                    { 86, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1993), "Jurassic 5", null, null, "artists_photo/jurassic-5-band.jpg", null, "Los Angeles, CA", null, "band" },
                    { 87, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2009), "Keinemusik", null, null, "artists_photo/keinemusik-band.jpg", null, "Berlin, Germany", null, "band" },
                    { 88, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1996), "Linkin Park", null, null, "artists_photo/linkin-park-band.jpg", null, "Agoura Hills, CA", null, "band" },
                    { 89, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1994), "Maroon 5", null, null, "artists_photo/maroon-5-band.jpg", null, "Los Angeles, CA", null, "band" },
                    { 90, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2002), "OneRepublic", null, null, "artists_photo/onerepublic-band.jpg", null, "Colorado Springs, CO", null, "band" },
                    { 91, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2009), "Rae Sremmurd", null, null, "artists_photo/rae-sremmurd-band.jpg", null, "Tupelo, Mississippi", null, "band" },
                    { 92, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1994), "Rammstein", null, null, "artists_photo/rammstein-band.jpg", null, "Berlin, Germany", null, "band" },
                    { 93, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2017), "Shouse", null, null, "artists_photo/shouse-band.jpg", null, "Australia", null, "band" },
                    { 94, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2012), "The Chainsmokers", null, null, "artists_photo/the-chainsmokers-band.jpg", null, "New York, NY", null, "band" },
                    { 95, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2011), "The Neighbourhood", null, null, "artists_photo/the-neighbourhood-band.jpg", null, "Newbury Park, CA", null, "band" },
                    { 96, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1952), "The Platters", null, null, "artists_photo/the-platters-band.jpg", null, "Los Angeles, CA", null, "band" },
                    { 97, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2008), "Migos", null, null, "artists_photo/migos-band.jpg", null, "Lawrenceville, Georgia", null, "band" },
                    { 98, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2012), "The Vamps", null, null, "artists_photo/the-vamps-band.jpg", null, "London, England", null, "band" },
                    { 99, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2013), null, new DateTime(1991, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tom", "artists_photo/matoma.jpg", "Stræte Lagergren", "Norway", "Matoma", "person" },
                    { 100, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2017), null, new DateTime(2000, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hykeem", "artists_photo/baby-keem.jpg", "Carter Jr.", "Las Vegas, Nevada", "Baby Keem", "person" },
                    { 101, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2011), null, new DateTime(1988, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lukas", "artists_photo/lukas-graham.jpg", "Forchhammer", "Copenhagen, Denmark", "Lukas Graham", "person" },
                    { 102, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2016), null, new DateTime(1995, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Artist", "artists_photo/a-boogie-wit-da-hoodie.jpg", "Higgins", "Bronx, NY", "A Boogie wit da Hoodie", "person" },
                    { 103, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2001), null, new DateTime(1980, 5, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wouter", "artists_photo/gotye.jpg", "De Backer", "Brussels, Belgium", "Gotye", "person" },
                    { 104, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2004), null, new DateTime(1990, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kimbra", "artists_photo/kimbra.jpg", "Johnson", "New Zealand", "Kimbra", "person" },
                    { 105, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1990), null, new DateTime(1965, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dumitru", "artists_photo/dumitru-tibi.jpg", "Tibi", "Romania", "Dumitru Tibi", "person" },
                    { 106, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2018), null, new DateTime(2000, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Eazy", "artists_photo/lil-eazzyy.jpg", "Smith", "Detroit, Michigan", "Lil Eazzyy", "person" },
                    { 107, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2014), null, new DateTime(1997, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Freddie", "artists_photo/freddie-dredd.jpg", "Dredd", "Canada", "Freddie Dredd", "person" },
                    { 108, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2018), null, new DateTime(1995, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Maximilian", "artists_photo/nowhere.png", "Nowhere", "Berlin, Germany", "Nowhere", "person" },
                    { 109, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(1995), null, new DateTime(1970, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vali", "artists_photo/vali-vijelie.jpg", "Vijelie", "Romania", "Vali Vijelie", "person" },
                    { 110, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2017), null, new DateTime(1999, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Taurus", "artists_photo/polo-g.jpg", "Gonzalez", "Chicago, Illinois", "Polo G", "person" },
                    { 111, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(2019), null, new DateTime(1998, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Simon", "artists_photo/sdmnr.jpg", "SDMNR", "Berlin, Germany", "SDMNR", "person" }
                });

            migrationBuilder.InsertData(
                table: "Songs",
                columns: new[] { "Id", "AlbumId", "CreationDate", "Duration", "ImageUrl", "Mp3Url", "PlayCount", "Title", "TrackNumber" },
                values: new object[,]
                {
                    { 9, null, new DateTime(2020, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 178, "music_photo/bestiala.jpg", "music/bestiala.mp3", 0, "Bestiala", null },
                    { 15, null, new DateTime(2021, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 163, "music_photo/can-t-feel-myself-slowed-reverb.jpg", "music/can-t-feel-myself-slowed-reverb.mp3", 0, "Can't Feel Myself (Slowed & Reverb)", null },
                    { 19, null, new DateTime(2020, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 185, "music_photo/coochie-land.jpg", "music/coochie-land.mp3", 0, "Coochie Land", null },
                    { 21, null, new DateTime(2021, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 258, "music_photo/disfruto-extended-mix.jpg", "music/disfruto-extended-mix.mp3", 0, "Disfruto (Extended Mix)", null },
                    { 25, null, new DateTime(2017, 6, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 157, "music_photo/dumnezeu-n-a-dat-cu-palma-m-a-lovit-cu-pumnu.jpg", "music/dani-mocanu-dumnezeu-n-a-dat-cu-palma-m-a-lovit-cu-pumnu.mp3", 0, "Dumnezeu n-a dat cu palma m-a lovit cu pumnu", null },
                    { 27, null, new DateTime(2024, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 384, "music_photo/euphoria.jpg", "music/euphoria.mp3", 0, "euphoria", null },
                    { 28, null, new DateTime(2020, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 174, "music_photo/falling.jpg", "music/falling-summer-walker-remix.mp3", 0, "Falling", null },
                    { 29, null, new DateTime(2024, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 457, "music_photo/family-matters.jpg", "music/family-matters.mp3", 0, "Family Matters", null },
                    { 31, null, new DateTime(2018, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 212, "music_photo/fetele-din-club.jpg", "music/dani-mocanu-fetele-din-club.mp3", 0, "Fetele din club", null },
                    { 32, null, new DateTime(2022, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 157, "music_photo/final-warning.jpg", "music/final-warning.mp3", 0, "Final Warning", null },
                    { 34, null, new DateTime(1996, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 211, "music_photo/gangsta-luv.jpg", "music/gangsta-luv.mp3", 0, "Gangsta Luv", null },
                    { 36, null, new DateTime(2018, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 194, "music_photo/gassed-up.jpg", "music/gassed-up.mp3", 0, "Gassed Up", null },
                    { 40, null, new DateTime(2018, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 189, "music_photo/gipsy-style.jpg", "music/gipsy-style.mp3", 0, "Gipsy Style", null },
                    { 49, null, new DateTime(2017, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 255, "music_photo/immortal.jpg", "music/immortal.mp3", 0, "Immortal", null },
                    { 50, null, new DateTime(2022, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 207, "music_photo/in-the-air-spotify.jpg", "music/in-the-air.mp3", 0, "In The Air", null },
                    { 52, null, new DateTime(2021, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 184, "music_photo/intro.jpg", "music/intro.mp3", 0, "Intro", null },
                    { 53, null, new DateTime(2017, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 143, "music_photo/kooda.png", "music/kooda.mp3", 0, "KOODA", null },
                    { 55, null, new DateTime(1991, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 238, "music_photo/late-night-hour.jpg", "music/late-night-hour.mp3", 0, "Late Night Hour", null },
                    { 57, null, new DateTime(2018, 2, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 182, "music_photo/look-alive.jpg", "music/look-alive.mp3", 0, "Look Alive", null },
                    { 60, null, new DateTime(2010, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 207, "music_photo/m-am-indragostit-numai-de-ea.jpg", "music/m-am-indragostit-numai-de-ea.mp3", 0, "M-am indragostit numai de ea", null },
                    { 65, null, new DateTime(2019, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 214, "music_photo/middle-child.jpg", "music/middle-child.mp3", 0, "MIDDLE CHILD", null },
                    { 66, null, new DateTime(2020, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 162, "music_photo/mizgf-c-mashup.jpg", "music/mizgf-c-mashup.mp3", 0, "MIZGF.C Mashup", null },
                    { 69, null, new DateTime(2022, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 178, "music_photo/move.jpg", "music/move.mp3", 0, "Move", null },
                    { 70, null, new DateTime(2017, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 270, "music_photo/murder-on-my-mind.jpg", "music/murder-on-my-mind.mp3", 0, "Murder on My Mind", null },
                    { 73, null, new DateTime(2020, 4, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 186, "music_photo/neva-cared.jpg", "music/neva-cared.mp3", 0, "Neva Cared", null },
                    { 75, null, new DateTime(2019, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 193, "music_photo/no-effort.jpg", "music/no-effort.mp3", 0, "No Effort", null },
                    { 76, null, new DateTime(2023, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 161, "music_photo/no-snitching.jpg", "music/no-snitching.mp3", 0, "NO SNITCHING", null },
                    { 78, null, new DateTime(2024, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 275, "music_photo/not-like-us.jpg", "music/not-like-us.mp3", 0, "Not Like Us", null },
                    { 81, null, new DateTime(2023, 7, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 193, "music_photo/off-the-leash.jpg", "music/off-the-leash.mp3", 0, "Off The Leash", null },
                    { 82, null, new DateTime(2021, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 186, "music_photo/on-live.jpg", "music/on-live.mp3", 0, "On Live", null },
                    { 83, null, new DateTime(1994, 8, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 269, "music_photo/one-more-chance.jpg", "music/one-more-chance-stay-with-me-remix-2007-remaster.mp3", 0, "One More Chance", null },
                    { 85, null, new DateTime(2020, 7, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 129, "music_photo/onna-come-up.jpg", "music/onna-come-up.mp3", 0, "Onna Come Up", null },
                    { 87, null, new DateTime(2019, 7, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 130, "music_photo/orange-soda.jpg", "music/orange-soda.mp3", 0, "ORANGE SODA", null },
                    { 88, null, new DateTime(2022, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 158, "music_photo/ovo.png", "music/ovo.mp3", 0, "OVO", null },
                    { 90, null, new DateTime(2018, 3, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 183, "music_photo/potato-salad.jpg", "music/potato-salad.mp3", 0, "Potato Salad", null },
                    { 92, null, new DateTime(2015, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 238, "music_photo/prezentul-perfect.jpg", "music/prezentul-perfect.mp3", 0, "Prezentul Perfect", null },
                    { 99, null, new DateTime(2018, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 238, "music_photo/sa-mi-canti-cobzar.jpg", "music/sa-mi-canti-cobzar.mp3", 0, "Sa-Mi Canti Cobzar", null },
                    { 100, null, new DateTime(2021, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 108, "music_photo/save-me.jpg", "music/save-me.mp3", 0, "Save Me", null },
                    { 102, null, new DateTime(2015, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 230, "music_photo/see-you-again-wizz-khalifa.jpg", "music/see-you-again.mp3", 0, "See You Again", null },
                    { 103, null, new DateTime(2017, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 234, "music_photo/shape-of-you.jpg", "music/shape-of-you.mp3", 0, "Shape of You", null },
                    { 109, null, new DateTime(2011, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 245, "music_photo/somebody-that-i-used-to-know.jpg", "music/somebody-that-i-used-to-know.mp3", 0, "Somebody That I Used To Know", null },
                    { 117, null, new DateTime(2019, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 126, "music_photo/talento-bari.jpg", "music/talento-bari.mp3", 0, "Talento Bari", null },
                    { 118, null, new DateTime(2020, 7, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 195, "music_photo/took-her-to-the-o.jpg", "music/took-her-to-the-o.mp3", 0, "Took Her To The O", null },
                    { 121, null, new DateTime(2021, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 172, "music_photo/trumpet-lights.jpg", "music/trumpet-lights.mp3", 0, "Trumpet Lights", null },
                    { 124, null, new DateTime(2013, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 263, "music_photo/u-o-e-n-o.jpg", "music/u-o-e-n-o.mp3", 0, "U.O.E.N.O.", null },
                    { 125, null, new DateTime(2019, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 205, "music_photo/un-milion-de-trandafiri.jpg", "music/un-milion-de-trandafiri.mp3", 0, "Un Milion De Trandafiri", null },
                    { 127, null, new DateTime(2017, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 261, "music_photo/vino-in-bratele-mele.jpg", "music/vino-in-bratele-mele.mp3", 0, "Vino in Bratele Mele", null },
                    { 129, null, new DateTime(2022, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 141, "music_photo/vroom.jpg", "music/vroom.mp3", 0, "VROOM", null },
                    { 132, null, new DateTime(2005, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 282, "music_photo/when-i-m-gone.jpg", "music/when-i-m-gone.mp3", 0, "When I'm Gone", null },
                    { 133, null, new DateTime(2021, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 399, "music_photo/won-t-forget-you.png", "music/won-t-forget-you.mp3", 0, "Won't Forget You", null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Country", "Email", "FirstName", "IsActive", "LastName", "PasswordHash", "Role", "Token" },
                values: new object[] { 1, "USA", "john@example.com", "John", true, "Doe", "$2a$11$zEX5P8Qp3A2LzXKITmis/uY3xjP4FO0kTJ9liz.3tsynP799iAAmK", "admin", "" });

            migrationBuilder.InsertData(
                table: "Albums",
                columns: new[] { "Id", "ArtistId", "Description", "Genre", "ImageUrl", "Label", "ReleaseDate", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Young Nudy's third studio album, released on August 8, 2025, featuring a blend of trap and hip-hop sounds with introspective lyrics and collaborations with top artists.", "Hip-Hop", "albums_photo/paradise.jpg", "RCA Records", new DateTime(2025, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "PARADISE" },
                    { 2, 70, "Travis Scott's third studio album featuring psychedelic and trap influences with stellar production and guest appearances.", "Hip-Hop", "albums_photo/astroworld.jpg", "Cactus Jack Records", new DateTime(2018, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "ASTROWORLD" },
                    { 3, 55, "Post Malone's second studio album blending hip-hop, pop, and rock elements with chart-topping hits.", "Pop/Hip-Hop", "albums_photo/beerbongs-and-bentleys.jpg", "Republic Records", new DateTime(2018, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Beerbongs & Bentleys" },
                    { 4, 25, "Traditional Romanian manele music compilation featuring party anthems and dance tracks.", "Manele", "albums_photo/big-party-manele-vol-6.jpg", "Cat Music", new DateTime(2020, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Big Party Manele, Vol. 6" },
                    { 5, 70, "Travis Scott's second studio album featuring dark, atmospheric production and introspective themes.", "Hip-Hop", "albums_photo/birds-in-the-trap-sing-mcknight.jpg", "Grand Hustle Records", new DateTime(2016, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Birds in the Trap Sing McKnight" },
                    { 6, 30, "Compilation album featuring hard-hitting hip-hop tracks and collaborations with various artists.", "Hip-Hop", "albums_photo/body-head-bangerz-vol-1.jpg", "Body Head Entertainment", new DateTime(2004, 3, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Body Head Bangerz, Vol. 1" },
                    { 7, 52, "Phil Collins' fourth solo studio album featuring emotional ballads and sophisticated pop compositions.", "Pop/Rock", "albums_photo/but-seriously-deluxe-edition.jpg", "Atlantic Records", new DateTime(1989, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "...But Seriously (Deluxe Edition)" },
                    { 8, 97, "Migos' debut studio album that helped define modern trap music with catchy hooks and triplet flows.", "Hip-Hop", "albums_photo/culture.jpg", "Quality Control Music", new DateTime(2017, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Culture" },
                    { 9, 34, "Kendrick Lamar's fourth studio album featuring complex lyricism and diverse production styles.", "Hip-Hop", "albums_photo/damn-collectors-edition.jpg", "Top Dawg Entertainment", new DateTime(2017, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "DAMN. COLLECTORS EDITION." },
                    { 10, 11, "Blueface's debut studio album showcasing his unique off-beat rap style and West Coast influence.", "Hip-Hop", "albums_photo/dirt-bag.jpg", "Cash Money Records", new DateTime(2019, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dirt Bag" },
                    { 11, 39, "Collaborative mixtape between Lil Baby and Gunna featuring melodic trap beats and autotuned vocals.", "Hip-Hop", "albums_photo/drip-harder.jpg", "Quality Control Music", new DateTime(2018, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Drip Harder" },
                    { 12, 70, "Travis Scott's double single release featuring high-energy production and signature vocal effects.", "Hip-Hop", "albums_photo/escape-plan-or-mafia.jpg", "Cactus Jack Records", new DateTime(2021, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "ESCAPE PLAN / MAFIA" },
                    { 13, 41, "Lil Uzi Vert's expanded version of Eternal Atake featuring space-age production and melodic rap.", "Hip-Hop", "albums_photo/eternal-atake-deluxe-luv-vs-the-world-2.jpg", "Generation Now", new DateTime(2020, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Eternal Atake (Deluxe) - LUV vs. The World 2" },
                    { 14, 13, "Cheloo's album showcasing Romanian underground hip-hop with socially conscious lyrics and experimental beats.", "Hip-Hop", "albums_photo/fabricant-de-gunoi.jpg", "Okapi Sound", new DateTime(2016, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fabricant de gunoi" },
                    { 15, 48, "Offset's debut solo album exploring personal themes of fatherhood and family relationships.", "Hip-Hop", "albums_photo/father-of-4.jpg", "Motown Records", new DateTime(2019, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "FATHER OF 4" },
                    { 16, 80, "Fetty Wap's self-titled debut album featuring his signature melodic rap style and catchy hooks.", "Hip-Hop", "albums_photo/fetty-wap-deluxe.jpg", "300 Entertainment", new DateTime(2015, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fetty Wap (Deluxe)" },
                    { 17, 59, "Rio Da Yung Og's mixtape featuring raw Detroit rap with street narratives and hard-hitting beats.", "Hip-Hop", "albums_photo/fiend-lives-atter.jpg", "Independent", new DateTime(2020, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fiend Lives Matter" },
                    { 18, 59, "Freddie Dredd's dark hip-hop project with horror-inspired themes and aggressive delivery.", "Hip-Hop", "albums_photo/freddie-s-nferno.jpg", "Independent", new DateTime(2020, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Freddie's Inferno" },
                    { 19, 15, "Coolio's second studio album featuring the iconic title track and West Coast hip-hop production.", "Hip-Hop", "albums_photo/gangsta-s-paradise.jpg", "Tommy Boy Records", new DateTime(1995, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gangsta's Paradise" },
                    { 20, 34, "Kendrick Lamar's major-label debut showcasing Compton street life through conceptual storytelling.", "Hip-Hop", "albums_photo/good-kid-m-a-a-d-city.jpg", "Aftermath Entertainment", new DateTime(2012, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "good kid, m.A.A.d city" },
                    { 21, 110, "Polo G's second studio album featuring introspective lyrics and melodic trap production.", "Hip-Hop", "albums_photo/hall-of-fame.jpg", "Columbia Records", new DateTime(2021, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hall of Fame" },
                    { 22, 94, "The Neighbourhood's fourth studio album exploring themes of change and self-reflection through alternative rock.", "Alternative Rock", "albums_photo/hard-to-imagine-the-neighbourhood-ever-changing.jpg", "Columbia Records", new DateTime(2018, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hard To Imagine The Neighbourhood Ever Changing" },
                    { 23, 25, "Florin Salam's compilation of international manele hits and popular Romanian folk adaptations.", "Manele", "albums_photo/hituri-mondiale.jpg", "Etno TV", new DateTime(2019, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hituri Mondiale" },
                    { 24, 102, "A Boogie wit da Hoodie's second studio album featuring melodic rap and R&B influences.", "Hip-Hop/R&B", "albums_photo/hoodie-szn.jpg", "Atlantic Records", new DateTime(2018, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hoodie SZN" },
                    { 25, 94, "The Neighbourhood's debut studio album blending alternative rock with hip-hop and electronic elements.", "Alternative Rock", "albums_photo/i-love-you.jpg", "Columbia Records", new DateTime(2013, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "I Love You." },
                    { 26, 4, "21 Savage's second studio album exploring personal growth and street experiences through introspective rap.", "Hip-Hop", "albums_photo/iam-gt-iwas.jpg", "Slaughter Gang", new DateTime(2018, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "i am > i was" },
                    { 27, 75, "Yeat's collaborative project with BNYX featuring experimental trap production and unique vocal delivery.", "Hip-Hop", "albums_photo/im-yeat.jpg", "Field Trip Recordings", new DateTime(2023, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "IM YEAT" },
                    { 28, 35, "Kid Cudi's experimental album blending hip-hop with psychedelic and alternative rock influences.", "Hip-Hop/Alternative", "albums_photo/insano.jpg", "Republic Records", new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "INSANO" },
                    { 29, 70, "Travis Scott and Cactus Jack collective's second compilation featuring label artists and collaborations.", "Hip-Hop", "albums_photo/jackboys-2.jpg", "Cactus Jack Records", new DateTime(2023, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "JACKBOYS 2" },
                    { 30, 13, "Cheloo and Lazar's collaborative album reimagining classic Romanian songs with hip-hop production.", "Hip-Hop", "albums_photo/killing-the-classics.jpg", "Okapi Sound", new DateTime(2018, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Killing the Classics" },
                    { 31, 88, "Three Days Grace's third studio album featuring heavy rock anthems and emotional introspection.", "Rock", "albums_photo/life-starts-now.jpg", "Jive Records", new DateTime(2009, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Life Starts Now" },
                    { 32, 42, "Lil Yachty's extended mixtape featuring melodic rap and collaborations with prominent hip-hop artists.", "Hip-Hop", "albums_photo/lil-boat-3-5.jpg", "Quality Control Music", new DateTime(2020, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lil Boat 3.5" },
                    { 33, 23, "Lukas Graham's self-titled debut international album featuring pop melodies with soulful vocals.", "Pop", "albums_photo/lukas-graham.jpg", "Warner Bros. Records", new DateTime(2015, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lukas Graham" },
                    { 34, 75, "Yeat's album showcasing his distinctive rage rap style with heavy 808s and distorted production.", "Hip-Hop", "albums_photo/lyfestyle.jpg", "Field Trip Recordings", new DateTime(2022, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "LYFESTYLE" },
                    { 35, 87, "Linkin Park's second studio album blending nu-metal with electronic elements and rap vocals.", "Nu-Metal", "albums_photo/meteora-bonus-edition.jpg", "Warner Bros. Records", new DateTime(2003, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Meteora (Bonus Edition)" },
                    { 36, 87, "Linkin Park's third studio album exploring more diverse musical styles beyond their nu-metal roots.", "Alternative Rock", "albums_photo/minutes-to-midnight.jpg", "Warner Bros. Records", new DateTime(2007, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Minutes to Midnight" },
                    { 37, 91, "Rammstein's third studio album featuring industrial metal with German lyrics and theatrical elements.", "Industrial Metal", "albums_photo/mutter.jpg", "Motor Music", new DateTime(2001, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mutter" },
                    { 38, 90, "OneRepublic's third studio album featuring pop-rock anthems with orchestral arrangements and powerful vocals.", "Pop Rock", "albums_photo/native.jpg", "Mosley Music Group", new DateTime(2013, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Native" },
                    { 39, 99, "The Vamps' album exploring themes of romance and nightlife through pop-rock melodies.", "Pop Rock", "albums_photo/night-day-night-edition.jpg", "EMI Records", new DateTime(2017, 7, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Night & Day (Night Edition)" },
                    { 40, 19, "Destroy Lonely's mixtape featuring atmospheric production and melodic trap vocals.", "Hip-Hop", "albums_photo/no-stylist.jpg", "Opium", new DateTime(2022, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "NO STYLIST" },
                    { 41, 41, "Lil Uzi Vert's third studio album featuring experimental production and genre-blending elements.", "Hip-Hop", "albums_photo/pink-tape.jpg", "Generation Now", new DateTime(2023, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pink Tape" },
                    { 42, 53, "Pitbull's sixth studio album featuring Latin-influenced pop and dance tracks with international collaborations.", "Pop/Dance", "albums_photo/planet-pit.jpg", "RCA Records", new DateTime(2011, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Planet Pit" },
                    { 43, 54, "Playboi Carti's self-titled debut mixtape introducing his minimalist trap style and ad-lib heavy delivery.", "Hip-Hop", "albums_photo/playboy-carti.jpg", "AWGE", new DateTime(2017, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Playboi Carti" },
                    { 44, 85, "Jurassic 5's second studio album featuring conscious hip-hop with jazz-influenced production.", "Hip-Hop", "albums_photo/power-in-numbers.jpg", "Interscope Records", new DateTime(2002, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Power In Numbers" },
                    { 45, 78, "Young Thug's second studio album exploring punk rock influences through experimental hip-hop production.", "Hip-Hop", "albums_photo/punk.jpg", "YSL Records", new DateTime(2021, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Punk" },
                    { 46, 28, "Compilation album featuring Detroit rap artists with hard-hitting beats and street narratives.", "Hip-Hop", "albums_photo/rap-good-as-hell.jpg", "Empire Distribution", new DateTime(2021, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rap Good As Hell" },
                    { 47, 56, "Puya's album celebrating Romanian culture through hip-hop with traditional folk music influences.", "Hip-Hop", "albums_photo/rom-nisme-partea-ii.jpg", "Cat Music", new DateTime(2019, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Românisme - Partea II" },
                    { 48, 4, "21 Savage and Metro Boomin's collaborative album featuring dark trap production and introspective lyrics.", "Hip-Hop", "albums_photo/savage-mode-2.jpg", "Slaughter Gang", new DateTime(2020, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Savage Mode 2" },
                    { 49, 4, "21 Savage and Metro Boomin's breakthrough collaborative mixtape defining their signature sound.", "Hip-Hop", "albums_photo/savage-mode.jpg", "Slaughter Gang", new DateTime(2016, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Savage Mode" },
                    { 50, 21, "Drake's fifth studio album featuring both rap and R&B sides with introspective and celebratory themes.", "Hip-Hop/R&B", "albums_photo/scorpion.jpg", "OVO Sound", new DateTime(2018, 6, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Scorpion" },
                    { 51, 9, "A$AP Ferg's second studio album featuring Harlem-influenced rap with trap production.", "Hip-Hop", "albums_photo/still-striving.jpg", "A$AP Worldwide", new DateTime(2017, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Still Striving" },
                    { 52, 61, "Ski Mask The Slump God's debut studio album featuring rapid-fire delivery and eclectic production.", "Hip-Hop", "albums_photo/stokeley.jpg", "Republic Records", new DateTime(2018, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "STOKELEY" },
                    { 53, 25, "Florin Salam's emotional manele album exploring themes of heartbreak and traditional Romanian music.", "Manele", "albums_photo/sunt-asa-de-suparat.jpg", "Etno TV", new DateTime(2018, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sunt asa de suparat" },
                    { 54, 84, "Grits' album blending Christian hip-hop with Southern rap influences and positive messaging.", "Christian Hip-Hop", "albums_photo/the-art-of-translation.jpg", "Gotee Records", new DateTime(2002, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Art of Translation" },
                    { 55, 24, "Eminem's fourth studio album featuring personal themes, social commentary, and masterful wordplay.", "Hip-Hop", "albums_photo/the-eminem-show.jpg", "Aftermath Entertainment", new DateTime(2002, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Eminem Show" },
                    { 56, 110, "Polo G's debut studio album establishing him as a leading voice in melodic rap and drill music.", "Hip-Hop", "albums_photo/the-goat.jpg", "Columbia Records", new DateTime(2020, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "THE GOAT" },
                    { 57, 95, "The Platters' classic doo-wop album featuring timeless vocal harmonies and romantic ballads.", "Doo-Wop", "albums_photo/the-great-pretender.jpg", "Mercury Records", new DateTime(1955, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Great Pretender" },
                    { 58, 69, "Soundtrack album from HBO's The Idol featuring contemporary pop and R&B collaborations.", "Pop/R&B", "albums_photo/the-idol-episode-4.jpg", "XO/Republic Records", new DateTime(2023, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Idol Episode 4" },
                    { 59, 83, "50 Cent's mixtape featuring G-Unit collaborations with hard-hitting East Coast hip-hop production.", "Hip-Hop", "albums_photo/the-kanan-tape.jpg", "G-Unit Records", new DateTime(2015, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Kanan Tape" },
                    { 60, 24, "Eminem's third studio album featuring controversial content and technical rap brilliance.", "Hip-Hop", "albums_photo/the-marshall-mathers-lp.jpg", "Aftermath Entertainment", new DateTime(2000, 5, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Marshall Mathers LP" },
                    { 61, 45, "Moneybagg Yo's third studio album featuring Southern rap with melodic hooks and street narratives.", "Hip-Hop", "albums_photo/time-served-deluxe.jpg", "N-Less Entertainment", new DateTime(2020, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Time Served (Deluxe)" },
                    { 62, 75, "Yeat's breakthrough mixtape introducing his signature bell-heavy production and unique vocal style.", "Hip-Hop", "albums_photo/up-2-me.jpg", "Field Trip Recordings", new DateTime(2021, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Up 2 Më" },
                    { 63, 70, "Travis Scott's fourth studio album featuring expansive production and high-profile collaborations.", "Hip-Hop", "albums_photo/utopia.jpg", "Cactus Jack Records", new DateTime(2023, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "UTOPIA" },
                    { 64, 25, "Vali Vijelie's greatest hits compilation showcasing the best of Romanian manele music.", "Manele", "albums_photo/vali-vijelie-best-of-vol-2.jpg", "Roton Music", new DateTime(2020, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vali Vijelie - Best of, Vol. 2" },
                    { 65, 54, "Playboi Carti's second studio album featuring experimental production and vampire aesthetic themes.", "Hip-Hop", "albums_photo/whole-lotta-red.jpg", "AWGE", new DateTime(2020, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Whole Lotta Red" },
                    { 66, 4, "21 Savage, Offset and Metro Boomin's surprise collaborative album with dark trap production.", "Hip-Hop", "albums_photo/without-arning.jpg", "Boominati Worldwide", new DateTime(2017, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Without Warning" },
                    { 67, 80, "Blackstreet's second studio album featuring R&B hits and smooth vocal harmonies.", "R&B", "albums_photo/another-level.jpg", "Interscope Records", new DateTime(1996, 5, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Another Level" },
                    { 68, 89, "Maroon 5's sixth studio album featuring pop-rock tracks with funk and R&B influences.", "Pop Rock", "albums_photo/red-pill-blues.jpg", "222 Records", new DateTime(2017, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Red Pill Blues" }
                });

            migrationBuilder.InsertData(
                table: "Playlists",
                columns: new[] { "Id", "CreatedAt", "Name", "Type", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Morning Motivation", "public", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hip-Hop Classics", "public", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 3, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Romanian Hits", "public", new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 4, new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Electronic Vibes", "private", new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 5, new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rock Anthems", "public", new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 }
                });

            migrationBuilder.InsertData(
                table: "SongAlternativeTitles",
                columns: new[] { "Id", "AlternativeTitle", "Language", "SongId" },
                values: new object[,]
                {
                    { 4, "Girls from the Club", "English", 31 },
                    { 5, "Gypsy Style", "English", 40 },
                    { 6, "I Fell in Love Only with Her", "English", 60 },
                    { 9, "Sing Me Cobzar", "English", 99 },
                    { 10, "Bari Talent", "English", 117 },
                    { 11, "A Million Roses", "English", 125 },
                    { 12, "Come Into My Arms", "English", 127 }
                });

            migrationBuilder.InsertData(
                table: "SongArtists",
                columns: new[] { "Id", "ArtistId", "SongId" },
                values: new object[,]
                {
                    { 13, 73, 9 },
                    { 21, 17, 15 },
                    { 27, 76, 19 },
                    { 29, 8, 21 },
                    { 33, 18, 25 },
                    { 35, 34, 27 },
                    { 36, 71, 28 },
                    { 37, 64, 28 },
                    { 38, 21, 29 },
                    { 40, 18, 31 },
                    { 41, 47, 32 },
                    { 45, 2, 34 },
                    { 48, 14, 36 },
                    { 56, 16, 40 },
                    { 68, 4, 49 },
                    { 69, 19, 50 },
                    { 71, 108, 52 },
                    { 72, 3, 53 },
                    { 75, 30, 55 },
                    { 77, 21, 57 },
                    { 80, 22, 60 },
                    { 85, 31, 65 },
                    { 86, 72, 66 },
                    { 89, 5, 69 },
                    { 90, 62, 69 },
                    { 91, 87, 69 },
                    { 92, 50, 69 },
                    { 93, 77, 70 },
                    { 96, 47, 73 },
                    { 99, 66, 75 },
                    { 100, 40, 76 },
                    { 102, 34, 78 },
                    { 105, 65, 81 },
                    { 106, 79, 81 },
                    { 107, 111, 82 },
                    { 108, 68, 83 },
                    { 112, 106, 85 },
                    { 114, 100, 87 },
                    { 115, 6, 88 },
                    { 117, 72, 90 },
                    { 118, 10, 90 },
                    { 120, 13, 92 },
                    { 130, 105, 99 },
                    { 131, 58, 100 },
                    { 133, 74, 102 },
                    { 134, 23, 103 },
                    { 141, 103, 109 },
                    { 150, 16, 117 },
                    { 151, 36, 118 },
                    { 155, 7, 121 },
                    { 158, 60, 124 },
                    { 159, 26, 124 },
                    { 160, 25, 125 },
                    { 162, 25, 127 },
                    { 164, 65, 129 },
                    { 169, 24, 132 },
                    { 170, 93, 133 },
                    { 175, 104, 109 },
                    { 176, 75, 82 },
                    { 177, 104, 109 }
                });

            migrationBuilder.InsertData(
                table: "PlaylistSongs",
                columns: new[] { "Id", "PlaylistId", "Position", "SongId" },
                values: new object[,]
                {
                    { 6, 2, 2, 83 },
                    { 12, 3, 3, 31 },
                    { 13, 3, 4, 121 },
                    { 14, 3, 5, 88 },
                    { 16, 4, 2, 69 },
                    { 17, 4, 3, 133 },
                    { 18, 4, 4, 21 }
                });

            migrationBuilder.InsertData(
                table: "Songs",
                columns: new[] { "Id", "AlbumId", "CreationDate", "Duration", "ImageUrl", "Mp3Url", "PlayCount", "Title", "TrackNumber" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 207, "music_photo/sugar.jpg", "music/sugar.mp3", 0, "SUGAR", 1 },
                    { 2, 34, new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 179, "music_photo/5brazy.jpg", "music/5brazy.mp3", 0, "5BRAZY", 1 },
                    { 3, 33, new DateTime(2015, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 238, "music_photo/7-years.jpg", "music/7-years.mp3", 0, "7 Years", 3 },
                    { 4, 39, new DateTime(2017, 7, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 198, "music_photo/all-night.jpg", "music/all-night.mp3", 0, "All Night", 5 },
                    { 5, 7, new DateTime(1989, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 323, "music_photo/another-day-in-paradise.jpg", "music/another-day-in-paradise-2016-remaster.mp3", 0, "Another Day in Paradise", 1 },
                    { 6, 48, new DateTime(2022, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 192, "music_photo/around-me.jpg", "music/around-me.mp3", 0, "Around Me", 8 },
                    { 7, 28, new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 239, "music_photo/at-the-party.jpg", "music/at-the-party.mp3", 0, "AT THE PARTY", 12 },
                    { 8, 41, new DateTime(2023, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 208, "music_photo/aye.jpg", "music/aye.mp3", 0, "Aye", 3 },
                    { 10, 60, new DateTime(2016, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 292, "music_photo/black-beatles.jpg", "music/black-beatles.mp3", 0, "Black Beatles", 4 },
                    { 11, 34, new DateTime(2023, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 171, "music_photo/breathe.jpg", "music/breathe.mp3", 0, "Breathe", 7 },
                    { 12, 45, new DateTime(2021, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 166, "music_photo/bubbly.jpg", "music/bubbly.mp3", 0, "Bubbly", 8 },
                    { 13, 14, new DateTime(2016, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 205, "music_photo/calamitati-literare.jpg", "music/calamitati-literare.mp3", 0, "Calamitati literare", 3 },
                    { 14, 6, new DateTime(2004, 3, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 215, "music_photo/can-t-be-touched.jpg", "music/can-t-be-touched.mp3", 0, "Can't Be Touched", 2 },
                    { 16, 26, new DateTime(2018, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 206, "music_photo/can-t-leave-without-it.jpg", "music/can-t-leave-without-it.mp3", 0, "can't leave without it", 15 },
                    { 17, 47, new DateTime(2019, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 262, "music_photo/change.png", "music/change.mp3", 0, "Change", 1 },
                    { 18, 11, new DateTime(2018, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 204, "music_photo/close-friends.jpg", "music/close-friends.mp3", 0, "Close Friends", 7 },
                    { 20, 38, new DateTime(2013, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 258, "music_photo/counting-stars.jpg", "music/counting-stars.mp3", 0, "Counting Stars", 5 },
                    { 22, 10, new DateTime(2019, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 153, "music_photo/disrespectful.jpg", "music/disrespectful.mp3", 0, "Disrespectful", 8 },
                    { 23, 23, new DateTime(2019, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 233, "music_photo/doar-dragostea.jpg", "music/doar-dragostea.mp3", 0, "Doar Dragostea", 4 },
                    { 24, 29, new DateTime(2023, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 239, "music_photo/dumbo.jpg", "music/dumbo.mp3", 0, "DUMBO", 3 },
                    { 26, 12, new DateTime(2021, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 150, "music_photo/excape-plan.jpg", "music/escape-plan.mp3", 0, "ESCAPE PLAN", 1 },
                    { 30, 52, new DateTime(2018, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 146, "music_photo/faucet-failure.jpg", "music/faucet-failure.mp3", 0, "Faucet Failure", 6 },
                    { 33, 32, new DateTime(2020, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 171, "music_photo/flex-up.jpg", "music/flex-up.mp3", 0, "Flex Up", 9 },
                    { 35, 19, new DateTime(1995, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 241, "music_photo/gangsta-s-paradise.jpg", "music/gangsta-s-paradise.mp3", 0, "Gangsta's Paradise", 1 },
                    { 37, 34, new DateTime(2022, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 171, "music_photo/geek-tim.jpg", "music/geek-tim.mp3", 0, "GEEK TIMË", 4 },
                    { 38, 61, new DateTime(2013, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 370, "music_photo/get-lucky.jpg", "music/get-lucky.mp3", 0, "Get Lucky", 8 },
                    { 39, 66, new DateTime(2017, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 269, "music_photo/ghostface-killers.jpg", "music/ghostface-killers.mp3", 0, "Ghostface Killers", 3 },
                    { 41, 58, new DateTime(2017, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 236, "music_photo/girls-like-you.jpg", "music/girls-like-you.mp3", 0, "Girls Like You", 7 },
                    { 42, 48, new DateTime(2020, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 194, "music_photo/glock-in-my-lap.jpg", "music/glock-in-my-lap.mp3", 0, "Glock In My Lap", 5 },
                    { 43, 56, new DateTime(2020, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 166, "music_photo/go-stupid.jpg", "music/go-stupid.mp3", 0, "Go Stupid", 11 },
                    { 44, 34, new DateTime(2022, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 204, "music_photo/go2work.jpg", "music/go2work.mp3", 0, "GO2WORK", 8 },
                    { 45, 9, new DateTime(2017, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 177, "music_photo/humble.jpg", "music/humble.mp3", 0, "HUMBLE.", 7 },
                    { 46, 59, new DateTime(2015, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 236, "music_photo/i-m-the-man.jpg", "music/i-m-the-man.mp3", 0, "I'm The Man", 4 },
                    { 47, 50, new DateTime(2018, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 215, "music_photo/i-m-upset.jpg", "music/i-m-upset.mp3", 0, "I'm Upset", 7 },
                    { 48, 27, new DateTime(2023, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 169, "music_photo/im-yeat.jpg", "music/im-yeat.mp3", 0, "IM YEAT", 1 },
                    { 51, 35, new DateTime(2003, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 217, "music_photo/in-the-end.jpg", "music/in-the-end.mp3", 0, "In the End", 8 },
                    { 54, 30, new DateTime(2018, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 361, "music_photo/la-noi-in-cartier-2.jpg", "music/la-noi-in-cartier-2.mp3", 0, "La noi in cartier 2", 1 },
                    { 56, 18, new DateTime(2020, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 170, "music_photo/limbo.jpg", "music/limbo.mp3", 0, "Limbo", 7 },
                    { 58, 24, new DateTime(2018, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 180, "music_photo/look-back-at-it.jpg", "music/look-back-at-it.mp3", 0, "Look Back at It", 8 },
                    { 59, 20, new DateTime(2012, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 351, "music_photo/m-a-a-d-city.jpg", "music/m-a-a-d-city.mp3", 0, "m.A.A.d city", 6 },
                    { 61, 43, new DateTime(2017, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 182, "music_photo/magnolia.jpg", "music/magnolia.mp3", 0, "Magnolia", 3 },
                    { 62, 4, new DateTime(2020, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 237, "music_photo/mai-stai.jpg", "music/mai-stai.mp3", 0, "Mai Stai", 8 },
                    { 63, 61, new DateTime(2020, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 184, "music_photo/me-vs-me.jpg", "music/me-vs-me.mp3", 0, "Me Vs Me", 6 },
                    { 64, 37, new DateTime(2001, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 280, "music_photo/mein-herz-brennt.jpg", "music/mein-herz-brennt.mp3", 0, "Mein Herz brennt", 1 },
                    { 67, 62, new DateTime(2021, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 161, "music_photo/mon-y-so-big.jpg", "music/mon-y-so-big.mp3", 0, "Monëy so big", 7 },
                    { 68, 20, new DateTime(2012, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 387, "music_photo/money-trees.jpg", "music/money-trees.mp3", 0, "Money Trees", 9 },
                    { 71, 63, new DateTime(2023, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 252, "music_photo/my-eyes.jpg", "music/my-eyes.mp3", 0, "MY EYES", 5 },
                    { 72, 17, new DateTime(2020, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 170, "music_photo/my-story.jpg", "music/my-story.mp3", 0, "My Story", 4 },
                    { 74, 67, new DateTime(1996, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 305, "music_photo/no-diggity.jpg", "music/no-diggity.mp3", 0, "No Diggity", 1 },
                    { 77, 40, new DateTime(2022, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 180, "music_photo/no-stylist.jpg", "music/nostylist.mp3", 0, "NOSTYLIST", 1 },
                    { 79, 64, new DateTime(2020, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 262, "music_photo/nu-suntem-la-fel.jpg", "music/nu-suntem-la-fel.mp3", 0, "Nu Suntem La Fel", 3 },
                    { 80, 35, new DateTime(2003, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 188, "music_photo/numb.jpg", "music/numb.mp3", 0, "Numb", 13 },
                    { 84, 58, new DateTime(2023, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 245, "music_photo/one-of-the-girls.jpg", "music/one-of-the-girls.mp3", 0, "One Of The Girls", 1 },
                    { 86, 54, new DateTime(2002, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 234, "music_photo/ooh-ahh.jpg", "music/ooh-ahh-my-life-be-like.mp3", 0, "Ooh Ahh", 1 },
                    { 89, 51, new DateTime(2017, 6, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 174, "music_photo/plain-jane.jpg", "music/plain-jane.mp3", 0, "Plain Jane", 7 },
                    { 91, 34, new DateTime(2023, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 265, "music_photo/power-trip.jpg", "music/power-trip.mp3", 0, "Power Trip", 12 },
                    { 93, 42, new DateTime(2011, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 232, "music_photo/rain-over-me.jpg", "music/rain-over-me.mp3", 0, "Rain Over Me", 8 },
                    { 94, 21, new DateTime(2021, 4, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 166, "music_photo/rapstar.jpg", "music/rapstar.mp3", 0, "RAPSTAR", 1 },
                    { 95, 66, new DateTime(2017, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 173, "music_photo/ric-flair-drip.jpg", "music/ric-flair-drip.mp3", 0, "Ric Flair Drip", 6 },
                    { 96, 3, new DateTime(2017, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 219, "music_photo/rockstar.jpg", "music/rockstar.mp3", 0, "rockstar", 4 },
                    { 97, 66, new DateTime(2005, 8, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 235, "music_photo/rosenrot.jpg", "music/rosenrot.mp3", 0, "Rosenrot", 1 },
                    { 98, 48, new DateTime(2020, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 196, "music_photo/runnin.jpg", "music/runnin.mp3", 0, "Runnin", 7 },
                    { 101, 5, new DateTime(2016, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 192, "music_photo/sdp-interlude.jpg", "music/sdp-interlude.mp3", 0, "sdp interlude", 4 },
                    { 104, 29, new DateTime(2023, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 194, "music_photo/shyne.jpg", "music/shyne.mp3", 0, "SHYNE", 6 },
                    { 105, 55, new DateTime(2002, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 340, "music_photo/sing-for-the-moment.jpg", "music/sing-for-the-moment.mp3", 0, "Sing for the Moment", 10 },
                    { 106, 65, new DateTime(2020, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 194, "music_photo/sky.jpg", "music/sky.mp3", 0, "Sky", 3 },
                    { 107, 8, new DateTime(2017, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 305, "music_photo/slippery.jpg", "music/slippery.mp3", 0, "Slippery", 9 },
                    { 108, 22, new DateTime(2018, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 207, "music_photo/softcore.jpg", "music/softcore.mp3", 0, "Softcore", 4 },
                    { 110, 37, new DateTime(2001, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 246, "music_photo/sonne-rammstein.jpg", "music/sonne-rammstein.mp3", 0, "Sonne", 2 },
                    { 111, 30, new DateTime(2018, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 303, "music_photo/spun-ce-nu-se-spune.jpg", "music/spun-ce-nu-se-spune.mp3", 0, "Spun ce nu se spune", 7 },
                    { 112, 60, new DateTime(2000, 5, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 405, "music_photo/stan.jpg", "music/stan.mp3", 0, "Stan", 3 },
                    { 113, 2, new DateTime(2018, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 271, "music_photo/stargazing.jpg", "music/stargazing.mp3", 0, "STARGAZING", 1 },
                    { 114, 65, new DateTime(2020, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 219, "music_photo/stop-breathing.jpg", "music/stop-breathing.mp3", 0, "Stop Breathing", 4 },
                    { 115, 25, new DateTime(2013, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 241, "music_photo/sweater-weather.jpg", "music/sweater-weather.mp3", 0, "Sweater Weather", 6 },
                    { 116, 40, new DateTime(2022, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 175, "music_photo/swgskool.jpg", "music/swgskool.mp3", 0, "SWGSKOOL", 3 },
                    { 119, 63, new DateTime(2023, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 224, "music_photo/topia-twins.jpg", "music/topia-twins.mp3", 0, "TOPIA TWINS", 11 },
                    { 120, 16, new DateTime(2014, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 223, "music_photo/trap-queen.jpg", "music/trap-queen.mp3", 0, "Trap Queen", 1 },
                    { 122, 62, new DateTime(2021, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 156, "music_photo/turban.jpg", "music/turban.mp3", 0, "Turban", 3 },
                    { 123, 57, new DateTime(1958, 4, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 168, "music_photo/twilight-time.jpg", "music/twilight-time.mp3", 0, "Twilight Time", 7 },
                    { 126, 65, new DateTime(2020, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 125, "music_photo/vamp-anthem.jpg", "music/vamp-anthem.mp3", 0, "Vamp Anthem", 1 },
                    { 128, 53, new DateTime(2018, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 294, "music_photo/vreau-sa-mi-impart-viata-cu-tine.jpg", "music/vreau-sa-mi-impart-viata-cu-tine.mp3", 0, "Vreau Sa-Mi Impart Viata Cu Tine", 1 },
                    { 130, 46, new DateTime(2021, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 179, "music_photo/wack-jumper.jpg", "music/wack-jumper.mp3", 0, "Wack Jumper", 2 },
                    { 131, 36, new DateTime(2007, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 206, "music_photo/what-i-ve-done.jpg", "music/what-i-ve-done.mp3", 0, "What I've Done", 2 },
                    { 134, 49, new DateTime(2016, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 259, "music_photo/x.jpg", "music/x.mp3", 0, "X", 9 },
                    { 135, 13, new DateTime(2020, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 220, "music_photo/yessirskiii.jpg", "music/yessirskiii.mp3", 0, "Yessirskiii", 8 }
                });

            migrationBuilder.InsertData(
                table: "PlaylistSongs",
                columns: new[] { "Id", "PlaylistId", "Position", "SongId" },
                values: new object[,]
                {
                    { 1, 1, 1, 1 },
                    { 2, 1, 2, 45 },
                    { 3, 1, 3, 94 },
                    { 4, 1, 4, 20 },
                    { 5, 2, 1, 35 },
                    { 7, 2, 3, 112 },
                    { 8, 2, 4, 68 },
                    { 9, 2, 5, 105 },
                    { 10, 3, 1, 17 },
                    { 11, 3, 2, 23 },
                    { 15, 4, 1, 38 },
                    { 19, 5, 1, 51 },
                    { 20, 5, 2, 80 },
                    { 21, 5, 3, 131 },
                    { 22, 5, 4, 110 },
                    { 23, 5, 5, 115 }
                });

            migrationBuilder.InsertData(
                table: "SongAlternativeTitles",
                columns: new[] { "Id", "AlternativeTitle", "Language", "SongId" },
                values: new object[,]
                {
                    { 1, "zahar", "Romanian", 1 },
                    { 2, "Schimbare", "Romanian", 17 },
                    { 3, "Only Love", "English", 23 },
                    { 7, "Stay More", "English", 62 },
                    { 8, "We're Not the Same", "English", 79 },
                    { 13, "I Want to Share My Life with You", "English", 128 }
                });

            migrationBuilder.InsertData(
                table: "SongArtists",
                columns: new[] { "Id", "ArtistId", "SongId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 75, 2 },
                    { 3, 57, 2 },
                    { 4, 101, 3 },
                    { 5, 98, 4 },
                    { 6, 52, 5 },
                    { 7, 44, 6 },
                    { 8, 35, 7 },
                    { 9, 51, 7 },
                    { 10, 70, 7 },
                    { 11, 41, 8 },
                    { 12, 70, 8 },
                    { 14, 91, 10 },
                    { 15, 75, 11 },
                    { 16, 78, 12 },
                    { 17, 21, 12 },
                    { 18, 70, 12 },
                    { 19, 13, 13 },
                    { 20, 30, 14 },
                    { 22, 4, 16 },
                    { 23, 56, 17 },
                    { 24, 33, 17 },
                    { 25, 27, 17 },
                    { 26, 39, 18 },
                    { 28, 90, 20 },
                    { 30, 11, 22 },
                    { 31, 25, 23 },
                    { 32, 70, 24 },
                    { 34, 70, 26 },
                    { 39, 61, 30 },
                    { 42, 42, 33 },
                    { 43, 26, 33 },
                    { 44, 54, 33 },
                    { 46, 15, 35 },
                    { 47, 37, 35 },
                    { 49, 75, 37 },
                    { 50, 83, 38 },
                    { 51, 51, 38 },
                    { 52, 46, 38 },
                    { 53, 4, 39 },
                    { 54, 48, 39 },
                    { 55, 44, 39 },
                    { 57, 89, 41 },
                    { 58, 4, 42 },
                    { 59, 44, 42 },
                    { 60, 47, 43 },
                    { 61, 63, 43 },
                    { 62, 75, 44 },
                    { 63, 34, 45 },
                    { 64, 84, 46 },
                    { 65, 21, 47 },
                    { 66, 75, 48 },
                    { 67, 12, 48 },
                    { 70, 88, 51 },
                    { 73, 13, 54 },
                    { 74, 38, 54 },
                    { 76, 59, 56 },
                    { 78, 102, 58 },
                    { 79, 34, 59 },
                    { 81, 54, 61 },
                    { 82, 109, 62 },
                    { 83, 45, 63 },
                    { 84, 92, 64 },
                    { 87, 75, 67 },
                    { 88, 34, 68 },
                    { 94, 70, 71 },
                    { 95, 59, 72 },
                    { 97, 82, 74 },
                    { 98, 20, 74 },
                    { 101, 19, 77 },
                    { 103, 25, 79 },
                    { 104, 88, 80 },
                    { 109, 69, 84 },
                    { 110, 32, 84 },
                    { 111, 43, 84 },
                    { 113, 84, 86 },
                    { 116, 9, 89 },
                    { 119, 75, 91 },
                    { 121, 53, 93 },
                    { 122, 110, 94 },
                    { 123, 48, 95 },
                    { 124, 44, 95 },
                    { 125, 55, 96 },
                    { 126, 4, 96 },
                    { 127, 91, 97 },
                    { 128, 4, 98 },
                    { 129, 44, 98 },
                    { 132, 70, 101 },
                    { 135, 70, 104 },
                    { 136, 29, 104 },
                    { 137, 24, 105 },
                    { 138, 54, 106 },
                    { 139, 57, 107 },
                    { 140, 94, 108 },
                    { 142, 91, 110 },
                    { 143, 13, 111 },
                    { 144, 38, 111 },
                    { 145, 24, 112 },
                    { 146, 70, 113 },
                    { 147, 54, 114 },
                    { 148, 95, 115 },
                    { 149, 19, 116 },
                    { 152, 70, 119 },
                    { 153, 4, 119 },
                    { 154, 80, 120 },
                    { 156, 75, 122 },
                    { 157, 95, 123 },
                    { 161, 54, 126 },
                    { 163, 25, 128 },
                    { 165, 28, 130 },
                    { 166, 49, 130 },
                    { 167, 67, 130 },
                    { 168, 88, 131 },
                    { 171, 4, 134 },
                    { 172, 26, 134 },
                    { 173, 41, 135 },
                    { 174, 4, 135 },
                    { 178, 99, 4 }
                });
        }
    }
}
