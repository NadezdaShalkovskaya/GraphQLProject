using GraphQLProject.DataAccess.Entiti;
using HotChocolate.Execution;
using HotChocolate.Subscriptions;

namespace GraphQLProject.DataAccess
{
    public class Subscription
    {
        [SubscribeAndResolve]
        public async ValueTask<ISourceStream<Department>>
            OnDepartmentCreate([Service]ITopicEventReceiver
            eventReceiver, CancellationToken cancellationToken)
        {
            return await eventReceiver.SubscribeAsync<Department>("DepartmentCreated", cancellationToken);
        }
        [SubscribeAndResolve]
        public async ValueTask<ISourceStream<Employee>>
            OnEmployeeGet([Service]ITopicEventReceiver
            eventReceiver, CancellationToken cancellationToken)
        {
            return await 
                eventReceiver.SubscribeAsync<Employee>("ReturnedEmployee", cancellationToken);
        }
    }
}
