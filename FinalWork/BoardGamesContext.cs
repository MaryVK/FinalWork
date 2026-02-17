using System;
using System.Collections.Generic;
using System.Text;
using FinalWork.Entities;
using Microsoft.EntityFrameworkCore;


using FinalWork.Entitites;

namespace FinalWork
{
    public class BoardGamesContext : DbContext
    {
        public DbSet<Game> Games { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Session> Sessions { get; set; }
    }
}
