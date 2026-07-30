using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.Entities;

namespace NMU.Infrastructure.Data;

public static class DbSeeder
{
    public static void Seed(ApplicationDbContext context)
    {
        if (context.Campuses.Any())
            return;

        // ===========================
        // Campus
        // ===========================
        var northCampus = new Campus
        {
            Name = "North Campus"
        };

        context.Campuses.Add(northCampus);
        context.SaveChanges();

        // ===========================
        // Buildings
        // ===========================
        var engineering = new Building
        {
            Name = "Engineering Building",
            CampusId = northCampus.Id
        };

        var science = new Building
        {
            Name = "Science Building",
            CampusId = northCampus.Id
        };

        context.Buildings.AddRange(engineering, science);
        context.SaveChanges();

        // ===========================
        // Floors
        // ===========================
        var engFloor1 = new Floor
        {
            Number = 1,
            BuildingId = engineering.Id
        };

        var engFloor2 = new Floor
        {
            Number = 2,
            BuildingId = engineering.Id
        };

        var sciFloor1 = new Floor
        {
            Number = 1,
            BuildingId = science.Id
        };

        context.Floors.AddRange(
            engFloor1,
            engFloor2,
            sciFloor1);

        context.SaveChanges();

        // ===========================
        // Rooms
        // ===========================
        context.Rooms.AddRange(

            new Room
            {
                RoomNumber = "E101",
                Description = "Engineering Lecture Hall",
                FloorId = engFloor1.Id
            },

            new Room
            {
                RoomNumber = "E102",
                Description = "Engineering Laboratory",
                FloorId = engFloor1.Id
            },

            new Room
            {
                RoomNumber = "E201",
                Description = "Engineering Computer Lab",
                FloorId = engFloor2.Id
            },

            new Room
            {
                RoomNumber = "E202",
                Description = "Engineering Staff Office",
                FloorId = engFloor2.Id
            },

            new Room
            {
                RoomNumber = "S101",
                Description = "Science Lecture Hall",
                FloorId = sciFloor1.Id
            },

            new Room
            {
                RoomNumber = "S102",
                Description = "Chemistry Laboratory",
                FloorId = sciFloor1.Id
            }

        );

        context.SaveChanges();
        // ===========================
        // Navigation Nodes
        // ===========================

        var entrance = new NavigationNode
        {
            Name = "Engineering Entrance",
            Type = "Entrance",
            BuildingId = engineering.Id,
            FloorId = engFloor1.Id
        };

        var corridor = new NavigationNode
        {
            Name = "Main Corridor",
            Type = "Corridor",
            BuildingId = engineering.Id,
            FloorId = engFloor1.Id
        };

        var e101 = new NavigationNode
        {
            Name = "E101",
            Type = "Room",
            BuildingId = engineering.Id,
            FloorId = engFloor1.Id,
            RoomId = context.Rooms.First(r => r.RoomNumber == "E101").Id
        };

        var e102 = new NavigationNode
        {
            Name = "E102",
            Type = "Room",
            BuildingId = engineering.Id,
            FloorId = engFloor1.Id,
            RoomId = context.Rooms.First(r => r.RoomNumber == "E102").Id
        };

        var stairs = new NavigationNode
        {
            Name = "Engineering Stairs",
            Type = "Stair",
            BuildingId = engineering.Id,
            FloorId = engFloor1.Id
        };

        var e201 = new NavigationNode
        {
            Name = "E201",
            Type = "Room",
            BuildingId = engineering.Id,
            FloorId = engFloor2.Id,
            RoomId = context.Rooms.First(r => r.RoomNumber == "E201").Id
        };

        context.NavigationNodes.AddRange(
            entrance,
            corridor,
            e101,
            e102,
            stairs,
            e201
        );

        context.SaveChanges();
        // ===========================
        // Navigation Edges
        // ===========================

        context.NavigationEdges.AddRange(

            new NavigationEdge
            {
                FromNodeId = entrance.Id,
                ToNodeId = corridor.Id,
                Distance = 10
            },

            new NavigationEdge
            {
                FromNodeId = corridor.Id,
                ToNodeId = entrance.Id,
                Distance = 10
            },

            new NavigationEdge
            {
                FromNodeId = corridor.Id,
                ToNodeId = e101.Id,
                Distance = 5
            },

            new NavigationEdge
            {
                FromNodeId = e101.Id,
                ToNodeId = corridor.Id,
                Distance = 5
            },

            new NavigationEdge
            {
                FromNodeId = corridor.Id,
                ToNodeId = e102.Id,
                Distance = 8
            },

            new NavigationEdge
            {
                FromNodeId = e102.Id,
                ToNodeId = corridor.Id,
                Distance = 8
            },

            new NavigationEdge
            {
                FromNodeId = corridor.Id,
                ToNodeId = stairs.Id,
                Distance = 12
            },

            new NavigationEdge
            {
                FromNodeId = stairs.Id,
                ToNodeId = corridor.Id,
                Distance = 12
            },

            new NavigationEdge
            {
                FromNodeId = stairs.Id,
                ToNodeId = e201.Id,
                Distance = 15
            },

            new NavigationEdge
            {
                FromNodeId = e201.Id,
                ToNodeId = stairs.Id,
                Distance = 15
            }

        );

        context.SaveChanges();
        context.QRCodes.AddRange(



    new QRCode

    {

        Code = "QR001",

        NavigationNodeId = entrance.Id

    },



    new QRCode

    {

        Code = "QR002",

        NavigationNodeId = corridor.Id

    },



    new QRCode

    {

        Code = "QR003",

        NavigationNodeId = e101.Id

    },



    new QRCode

    {

        Code = "QR004",

        NavigationNodeId = e102.Id

    },



    new QRCode

    {

        Code = "QR005",

        NavigationNodeId = stairs.Id

    },



    new QRCode

    {

        Code = "QR006",

        NavigationNodeId = e201.Id

    }



);



        context.SaveChanges();
    }
}
