using System;

namespace SIGA.Core.Interaction
{
    /// <summary>
    /// Contrato de um objeto que o jogador pode pegar e soltar.
    /// </summary>
    /// <remarks>
    /// Implementado por componentes dos pacotes de implementação (ex.: <c>XRIGrabbable</c>). O código do projeto
    /// encontra o componente pela interface:
    /// <code>GetComponent&lt;IGrabbable&gt;().Grabbed += OnGrab;</code>
    /// <see cref="Grabbed"/> é disparado quando o objeto passa de solto para pego e <see cref="Released"/> quando
    /// a última mão o solta. Ao trocar o objeto de mão, a implementação pode disparar <see cref="Released"/>
    /// seguido de <see cref="Grabbed"/>.
    /// </remarks>
    public interface IGrabbable
    {
        /// <summary>Indica se o objeto está sendo segurado.</summary>
        bool IsGrabbed { get; }

        /// <summary>Disparado quando o objeto é pego.</summary>
        event Action Grabbed;

        /// <summary>Disparado quando o objeto é solto.</summary>
        event Action Released;
    }
}
