# Discount Codes TCP Server

## Overview
This project implements the **server-side** of a discount code system.  
It supports:
- **Random discount code generation** (7–8 chars, unique, persistent).
- **Discount code usage/validation**.
- **TCP socket protocol** for communication with clients.
- **Persistent storage** in local text files (`data/codes.txt`, `data/used.txt`).
- **Concurrent request handling**.

A simple client app (`Discount.Client`) is included to test the server.  
Basic unit tests (`Discount.Tests`) are also included to demonstrate code quality.

## Protocol Specification

### Operations
- **0x01 Generate**
  - Request: `ushort count` (≤2000), `byte length` (7–8)  
  - Response: `1 byte` → `1 = OK`, `0 = Failed`

- **0x02 UseCode**
  - Request: `8 ASCII bytes` (discount code, padded with `\0` if shorter)  
  - Response: `1 byte`  
    - `0 = Success`  
    - `1 = NotFound`  
    - `2 = AlreadyUsed`  
    - `3 = InvalidFormat`  
    - `4 = Error`  

## Project Structure
DiscountCodes.sln
src/
Discount.Server/ # TCP server
Discount.Client/ # TCP client (optional, for testing)
tests/
Discount.Tests/ # Unit tests (xUnit)
data/
codes.txt # Stored codes
used.txt # Used codes