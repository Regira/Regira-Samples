import type { AxiosInstance } from "axios"
import { EntityServiceBase, type IConfig } from "@regira/modules/vue/entities"
import Entity from "./Entity"
import OrderLine from "../order-lines/Entity"

export class EntityService extends EntityServiceBase<Entity> {
    constructor(axios: AxiosInstance, config: IConfig) {
        super(axios, config)
    }

    // Keep this IDEMPOTENT — it runs inside computeds (fromPool, FormModalButton.modalTitle). Return an
    // existing instance untouched, and guard every conversion you add. Dates: liftDates (imported beside
    // EntityServiceBase) converts only a string, so it is guarded already:
    //   liftDates(e, "publishedOn", "dueOn")
    // and owned-collection lifts, where a fresh array is a mutation just like a fresh Date:
    //   if (e.children?.some((row) => !(row instanceof Child))) e.children = e.children.map((row) => Child.create(row))
    // An unconditional conversion throws "Maximum recursive updates exceeded" against a LIBRARY component.
    override toEntity(item: object): Entity {
        if (item instanceof Entity) return item
        const e = Object.assign(this.createInstance(Entity as new () => Entity), item || {})
        // lift the owned rows into their model (guarded: toEntity must stay idempotent)
        if (e.orderLines?.some((row) => !(row instanceof OrderLine))) e.orderLines = e.orderLines.map((row) => OrderLine.create(row))
        return e
    }
}

export default EntityService
