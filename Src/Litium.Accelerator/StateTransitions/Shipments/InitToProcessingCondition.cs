using Litium.Sales;
using Litium.StateTransitions;
using Litium.Validations;

namespace Litium.Accelerator.StateTransitions.Shipments
{
    public class InitToProcessingCondition : StateTransitionValidationRule<Shipment>
    {
        private readonly OrderService _orderService;

        public InitToProcessingCondition(OrderService orderService)
        {
            _orderService = orderService;
        }
        public override string FromState => ShipmentState.Init;

        public override string ToState => ShipmentState.Processing;

        // Skip validation if the order is imported.
        public override bool ShouldSkipValidation(Shipment entity)
        {
            var order = _orderService.Get<Order>(entity.OrderSystemId); 
            return order?.Imported ?? false;
        }
        public override ValidationResult Validate(Shipment entity)
        {
            // Add your own buissnisslogic validation for init to processing transition.
            return new ValidationResult();
        }
    }
}
