using Litium.Sales;
using Litium.StateTransitions;
using Litium.Validations;

namespace Litium.Accelerator.StateTransitions.Shipments
{
    public class ProcessingToReadyToShipCondition : StateTransitionValidationRule<Shipment>
    {
        private readonly OrderService _orderService;

        public ProcessingToReadyToShipCondition(OrderService orderService)
        {
            _orderService = orderService;
        }
        public override string FromState => ShipmentState.Processing;

        public override string ToState => ShipmentState.ReadyToShip;

        // Skip validation if the order is imported.
        public override bool ShouldSkipValidation(Shipment entity)
        {
            var order = _orderService.Get<Order>(entity.OrderSystemId);
            return order?.Imported ?? false;
        }

        public override ValidationResult Validate(Shipment entity)
        {
            // Add your own buissnisslogic validation for processing to ready to ship transition.
            return new ValidationResult();
        }
    }
}
