using Azure.Messaging.ServiceBus;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using workshop.calculator;
using workshop.publisher;

namespace workshop.tests
{
    public class PublisherTests
    {
        [Test]
        public async Task SendMessageAsync_SendsHelloWorldMessage()
        {
            // Arrange
            var mockSender = new Mock<ServiceBusSender>();
            var mockClient = new Mock<ServiceBusClient>();

            mockClient
                .Setup(c => c.CreateSender("calculations-queue"))
                .Returns(mockSender.Object);

            var publisher = new QueuePublisher(mockClient.Object);

            // Act
            await publisher.SendMessageAsync("Hello World");

            // Assert
            mockSender.Verify(s =>
                s.SendMessageAsync(It.Is<ServiceBusMessage>(m => m.Body.ToString() == "Hello World"),
                default), Times.Once);
        }
    }
}

