The Notification Lifecycle
Pending: The request has been received by the API and saved to the DB.

InQueue: The request has been published to RabbitMQ.

Sending: A Worker has picked it up and is talking to Twilio/SendGrid.

Success (Terminal State): The provider confirmed delivery.

Retrying: The provider failed, but we haven't reached the max retry limit.

Failed (Terminal State): The provider failed and we gave up (it goes to the Dead Letter Queue).