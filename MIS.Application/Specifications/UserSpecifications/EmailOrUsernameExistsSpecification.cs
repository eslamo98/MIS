using MIS.Application.Specifications;
using MIS.Domain.Entities;

namespace MIS.Infrastructure.Specifications.UserSpecifications
{
    /// <summary>
    /// Checks whether a user with the given username OR email already exists.
    /// Designed for use with AnyAsync — stops at first match, never loads the entity.
    /// </summary>
    public class EmailOrUsernameExistsSpecification : BaseSpecification<User, User>
    {
        /// <summary>
        /// Check by username only
        /// </summary>
        public EmailOrUsernameExistsSpecification(string username)
        {
            AddCriteria(u => u.UserName == username);
        }

        /// <summary>
        /// Check by email only
        /// </summary>
        public EmailOrUsernameExistsSpecification(string email, bool isEmail)
        {
            AddCriteria(u => u.Email == email);
        }

        /// <summary>
        /// Check by both username AND email at once (OR logic)
        /// Useful to detect any conflict in a single query
        /// </summary>
        public EmailOrUsernameExistsSpecification(string username, string email)
        {
            AddCriteria(u => u.UserName == username || u.Email == email);
        }
    }
}