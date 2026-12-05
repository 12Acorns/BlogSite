using System;
using System.Collections.Generic;
using System.Text;

namespace BlogSite.Abstractions.Entities;

public class BlogEntity
{
	public int BlogEntityId { get; set; }
	public Guid Reference { get; set; }
	public ProfileEntity[] Authors { get; set; }
}