using System.Net.Mail;

namespace BlogSite.Abstractions.Domains.Links;

public readonly union ContactLink(MailAddress, SocialsLink);
