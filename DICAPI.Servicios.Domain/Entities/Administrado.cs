using System;

namespace DICAPI.Servicios.Domain.Entities;

public class Administrado
{
    // Llave primaria - bigint mapea a long en C#
    public long IdAdministrado { get; init; }

    // Datos Personales / Razón Social
    public string? NomAdministrado { get; init; }
    public string? ApPatAdministrado { get; init; }
    public string? ApMatAdministrado { get; init; }
    public string? RazonSocial { get; init; }
    public bool UnApellidoSN { get; init; } // bit -> bool

    // Identificación y Contacto
    public string TipoDocIdentidad { get; init; } = string.Empty; // NOT NULL
    public string NumTipoDocumento { get; init; } = string.Empty; // NOT NULL
    public string? EmailAdministrado { get; init; }
    public string? EmailAdministradoTL { get; init; }
    public string? Telefono { get; init; }
    public string? TelefonoTL { get; init; }
    public string? Direccion { get; init; }
    public int? IdDistrito { get; init; }

    // Estado del Tipo de Persona
    public bool PersonaJuridicaSN { get; init; } // bit NOT NULL -> bool

    // Auditoría / Inserción
    public string UsuarioInsercion { get; init; } = string.Empty; // NOT NULL
    public DateTime FechaInsercion { get; init; } // NOT NULL

    // Auditoría / Actualización
    public string? UsuarioActualizacion { get; init; }
    public DateTime? FechaActualizacion { get; init; }

    // Campos de Control y Validación (RENIEC / RUC / Migración)
    public bool? Migrado { get; init; }
    public bool? Reniec { get; init; }
    public bool? RucValido { get; init; }
    public bool? VerificadoReniec { get; init; }
    public bool? CoincideReniec { get; init; }
    public bool? Flag { get; init; }
    public bool? TieneUsuarioBoletaWebSN { get; init; }

    // Datos de Anulación
    public int? EstadoAnulacion { get; init; }
    public string? MotivoAnulacion { get; init; }
    public DateTime? FechaAnulacion { get; init; }

    // Trazabilidad de Red, Sistema y Observaciones
    public string? Sistema { get; init; }
    public string? FormReg { get; init; }
    public string? IPReg { get; init; }
    public string? FormMod { get; init; }
    public string? IPMod { get; init; }
    public string? ObsControl { get; init; }
    public string? Observacion { get; init; }

    // Campos Temporales o Históricos
    public int? IdAnterior { get; init; }
    public decimal? TmpPerCodPer { get; init; } // numeric(8,0) -> decimal
    public string? TmpPerCodCap { get; init; }
}