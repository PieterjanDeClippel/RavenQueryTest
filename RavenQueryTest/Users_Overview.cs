using Raven.Client.Documents.Indexes;
using Raven.Client.Documents.Linq;

namespace RavenQueryTest;


//internal class Users_Overview : AbstractIndexCreationTask<User>
//{
//    public Users_Overview()
//    {
//        Map = users => from user in users
//                       select new VUser
//                       {
//                           Name = user.Name,
//                           CanLogin = !new[] { "Unregistered", "Pending", "WaitingEmailConfirmation" }.Contains(user.Status),
//                           //CanLogin = user.Status.In(new[] { "Unregistered", "Pending", "WaitingEmailConfirmation" }),
//                           HasPassword = !string.IsNullOrEmpty(user.Password)
//                       };

//        StoreAllFields(FieldStorage.Yes);
//    }
//}
