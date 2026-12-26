import type { AxiosInstance } from "axios"
import { EntityServiceBase, liftDates, type IConfig } from "@regira/modules/vue/entities"
import Entity from "./Entity"
import ReservationAttendee from "../reservation-attendees/Entity"

export class EntityService extends EntityServiceBase<Entity> {
    constructor(axios: AxiosInstance, config: IConfig) {
        super(axios, config)
    }

    // idempotent: runs inside computeds — every conversion is guarded
    override toEntity(item: object): Entity {
        const e = item instanceof Entity ? item : Object.assign(this.createInstance(Entity as new () => Entity), item || {})
        liftDates(e, "start", "end", "cancelledOn")
        if (e.attendees?.some((row) => !(row instanceof ReservationAttendee))) e.attendees = e.attendees.map((row) => ReservationAttendee.create(row))
        return e
    }

    // --- workflow endpoints (ReservationWorkflowController) — each answers { item } like GET /{id} ---
    approveRoom(id: number, roomId: number, note?: string): Promise<Entity> {
        return this.postAction(`${id}/rooms/${roomId}/approve`, note)
    }
    rejectRoom(id: number, roomId: number, note?: string): Promise<Entity> {
        return this.postAction(`${id}/rooms/${roomId}/reject`, note)
    }
    cancel(id: number, reason?: string): Promise<Entity> {
        return this.postAction(`${id}/cancel`, reason)
    }
    private async postAction(path: string, note?: string): Promise<Entity> {
        const { data } = await this.axios.post(`${this.config.api}/${path}`, { note })
        return this.processItem(data.item)!
    }
}

export default EntityService
