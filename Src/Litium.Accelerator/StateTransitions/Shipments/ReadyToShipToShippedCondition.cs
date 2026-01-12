using Litium.Sales;
using Litium.StateTransitions;
using Litium.Validations;

namespace Litium.Accelerator.StateTransitions.Shipments
{
    public class ReadyToShipToShippedCondition : StateTransitionValidationRule<Shipment>
    {
        private readonly OrderService _orderService;

        public ReadyToShipToShippedCondition(OrderService orderService)
        {
            _orderService = orderService;
        }
        public override string FromState => ShipmentState.ReadyToShip;

        public override string ToState => ShipmentState.Shipped;

        // Skip validation if the order is imported.
        public override bool ShouldSkipValidation(Shipment entity)
        {
            var order = _orderService.Get<Order>(entity.OrderSystemId);
            return order?.Imported ?? false;
        }
        public override ValidationResult Validate(Shipment entity)
        {
            // Add your own buissnisslogic validation for ready to ship to shipped transition.
            return new ValidationResult();
        }
    }
}
