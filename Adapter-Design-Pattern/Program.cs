using Adapter_Design_Pattern;

IVehicle car = new Car();
IVehicle bicycle = new BicycleAdapter(new Bicycle());



bicycle.SoundHorn();