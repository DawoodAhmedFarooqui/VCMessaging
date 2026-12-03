namespace VCMessaging.Application.Exceptions;

public class NotFoundException(string message) : Exception(message);
public class TemplateProcessorException(string message) : Exception(message);