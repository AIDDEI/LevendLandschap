import socket
import json

def create_sender(port):
    # Create a UDP socket for sending
    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    udp_ip = "127.0.0.1"
    return sock, udp_ip, port

def send_data(sock, udp_ip, port, data):
    # Serialize data to JSON and send it as a UDP packet to the given address
    message = json.dumps(data).encode('utf-8')
    sock.sendto(message, (udp_ip, port))