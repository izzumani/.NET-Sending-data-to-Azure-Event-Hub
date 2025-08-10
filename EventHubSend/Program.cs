
using System.Text;
using System.Text.Json;
using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Producer;
using EventHubSend;

List<Device> deviceList = new List<Device>()
{
    new Device() { deviceId = "D1",temperature=40.0f},
    new Device() { deviceId = "D1",temperature=39.9f},
    new Device() { deviceId = "D2",temperature=36.4f},
    new Device() { deviceId = "D2",temperature=37.4f},
    new Device() { deviceId = "D3",temperature=38.9f},
    new Device() { deviceId = "D4",temperature=35.4f},
};

await SendEvents(deviceList);

async Task SendEvents(List<Device> deviceData)
{
    string connectionString="Endpoint=sb://<your-event-hub-namespace>.servicebus.windows.net/;SharedAccessKeyName=<your-shared-access-key-name>;SharedAccessKey=<your-shared-access-key>;EntityPath=<your-event-hub-name>";

    EventHubProducerClient eventHubProducerClient= new EventHubProducerClient(connectionString);

    using EventDataBatch eventDataBatch = await eventHubProducerClient.CreateBatchAsync();
    {
        foreach(Device device in deviceData)
        eventDataBatch.TryAdd(new EventData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(device))));
    }

    await eventHubProducerClient.SendAsync(eventDataBatch);
    Console.WriteLine("Data Sent");
    await eventHubProducerClient.CloseAsync();
    await eventHubProducerClient.DisposeAsync();
}

