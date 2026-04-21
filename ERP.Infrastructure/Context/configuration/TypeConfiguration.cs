using ERP.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Type = ERP.Domain.Entities.Type;

namespace ERP.Infrastructure.Context.configuration
{
    public class TypeConfiguration : IEntityTypeConfiguration<Domain.Entities.Type>
    {
        public void Configure(EntityTypeBuilder<Type> builder)
        {
            builder.Property(p=>p.Id).UseIdentityColumn(1, 1);
        }
    }
}
