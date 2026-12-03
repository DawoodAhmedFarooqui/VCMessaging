namespace VCMessaging.Application.Models;

public record CustomerResponseDTO(int Id, string CreditNumber, string Name, string PhoneNumber,
                                  decimal Amount,
                                  DateOnly DueDate);