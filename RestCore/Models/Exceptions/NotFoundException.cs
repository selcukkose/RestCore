namespace RestCore.Models.Exceptions;

public class NotFoundException(string key, string objName) : Exception($"{objName} not found by key {key}");