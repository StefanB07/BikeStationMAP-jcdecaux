package com.mog.generated;

public class Main {
    public static void main(String[] args) {
        try {
            Service1 service = new Service1();
            IService1 proxy = service.getBasicHttpBindingIService1();

            // coord + contract settings
            double origLat = 43.6044;
            double origLng = 1.4442;
            double destLat = 43.6100;
            double destLng = 1.4300;
            String contract = "toulouse";

            System.out.println("=== Closest Stations ===");
            Station origin = null;
            Station destination = null;
            try { origin = proxy.closestStation(origLat, origLng, contract); } catch (Exception e) { System.err.println("Origin station lookup failed: " + e.getMessage()); }
            try { destination = proxy.closestStation(destLat, destLng, contract); } catch (Exception e) { System.err.println("Destination station lookup failed: " + e.getMessage()); }

            printStation("Origin", origin);
            printStation("Destination", destination);
        } catch (Exception e) {
            System.err.println("General error: " + e.getMessage());
            e.printStackTrace();
        }
    }

    private static void printStation(String label, Station s) {
        System.out.println(label + " station:");
        if (s == null) { System.out.println("  (none)\n"); return; }
        String name = s.getName() != null ? s.getName().getValue() : "(no name)";
        Position pos = s.getPosition() != null ? s.getPosition().getValue() : null;
        System.out.println("  name: " + name);
        if (pos != null) System.out.printf("  coords: (%.6f, %.6f)%n", pos.getLat(), pos.getLng());
        System.out.println("  bikes available: " + s.getAvailableBikes());
        System.out.println("  stands available: " + s.getAvailableBikeStands() + "\n");
    }
}